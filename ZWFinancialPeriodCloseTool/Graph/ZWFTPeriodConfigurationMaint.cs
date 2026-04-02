using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.EP;
using PX.Objects.GL;
using PX.Objects.GL.FinPeriods;
using PX.Objects.GL.FinPeriods.TableDefinition;
using System;
using System.Collections;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using static PX.Objects.FA.FABookSettings.midMonthType;
using static PX.SM.PXEmailSyncOperation;
using static ZWFinancialPeriodCloseTool.Descriptor.Constants;
using Messages = ZWFinancialPeriodCloseTool.Descriptor.Messages;

namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTPeriodConfigurationMaint : PXGraph<ZWFTPeriodConfigurationMaint, ZWFTPeriodConfiguration>
    {
        #region View
        // Primary View
        public SelectFrom<ZWFTPeriodConfiguration>.View PeriodConfiguration;

        //Period View
        public SelectFrom<ZWFTPeriodDetail>
    .Where<ZWFTPeriodDetail.periodID
        .IsEqual<ZWFTPeriodConfiguration.periodID.FromCurrent>>
    .View PeriodDetails;

        public PXSelect<ZWFTTaskGenerationDetail> TaskGenerationDetails;

        public PXSelectReadonly<ZWFTPeriodDetail> ReadonlyPeriodDetails;

        //AutoNumbering View
        public PXSetup<ZWFTPreferancesSetup> Setup;
        #endregion

        #region Actions


        public PXSave<ZWFTPeriodConfiguration> Save;
        public PXCancel<ZWFTPeriodConfiguration> Cancel;
        public PXDelete<ZWFTPeriodConfiguration> Delete;

        [PXUIField(DisplayName = "Delete")]
        [PXDeleteButton(ConfirmationType = PXConfirmationType.Unspecified)]
        protected virtual IEnumerable delete(PXAdapter adapter)
        {
            var header = PeriodConfiguration.Current;

            if (header == null) return adapter.Get();

            if (PeriodConfiguration.Ask("Confirm Delete",
                "Selected plan has periods mapped. Deleting the configuration will also unmap the connected periods. Do you want to proceed?",
                MessageButtons.YesNo, MessageIcon.Warning) != WebDialogResult.Yes)
            {
                return adapter.Get();
            }

            foreach (ZWFTPeriodDetail detail in PeriodDetails.Select())
            {
                PeriodDetails.Delete(detail);
            }

            PeriodConfiguration.Delete(header);

            this.Actions.PressSave();

            throw new PXRedirectRequiredException(this, string.Empty, PXBaseRedirectException.WindowMode.Same);
        }


        public PXAction<ZWFTPeriodConfiguration> LoadPeriods;

        [PXUIField(DisplayName = "Load Periods", MapEnableRights = PXCacheRights.Select)]
        [PXButton(CommitChanges = true)]
        protected virtual void loadPeriods()
        {
            var header = PeriodConfiguration.Current;
            if (header == null)
                return;

            if (header.BranchID == null ||
                string.IsNullOrWhiteSpace(header.FromYear) ||
                string.IsNullOrWhiteSpace(header.ToYear))
                return;

            Branch branch = PXSelect<
                Branch,
                Where<Branch.branchID, Equal<Required<Branch.branchID>>>>
                .Select(this, header.BranchID);

            if (branch?.OrganizationID == null)
                return;

            int? orgID = branch.OrganizationID;
            int fromYear = int.Parse(header.FromYear);
            int toYear = int.Parse(header.ToYear);

            var existingDetails = PeriodDetails.Select()
                .RowCast<ZWFTPeriodDetail>()
                .ToList();

            var selectedPeriodIDs = existingDetails
                .Where(x => x.Selected == true)
                .Select(x => x.FinPeriodID)
                .ToHashSet();

            foreach (FinPeriod period in PXSelect<
        FinPeriod,
        Where<
            FinPeriod.organizationID, Equal<Required<FinPeriod.organizationID>>,
            And<FinPeriod.finYear, Between<Required<FinPeriod.finYear>, Required<FinPeriod.finYear>>,
            And<FinPeriod.status, Equal<FinPeriod.status.open>>>>>
        .Select(this, orgID, header.FromYear, header.ToYear))
            {
                var existing = PeriodDetails.Select()
                    .RowCast<ZWFTPeriodDetail>()
                    .FirstOrDefault(d => d.FinPeriodID == period.FinPeriodID);

                if (existing != null)
                    continue;

                PeriodDetails.Insert(new ZWFTPeriodDetail
                {
                    FinPeriodID = period.FinPeriodID,
                    StartDate = period.StartDate,
                    EndDate = period.EndDate,
                    Description = period.Descr,
                    Selected = selectedPeriodIDs.Contains(period.FinPeriodID)
                });
            }

            UpdateHeaderDates();



        }
        #endregion

        #region Hidden Action - Mark Reminder Sent
        public PXAction<ZWFTPeriodConfiguration> MarkReminderSent;
        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Mark Reminder Sent", Visible = true)]
        protected virtual void markReminderSent()
        {
            ZWFTPeriodConfiguration config = PeriodConfiguration.Current;

            if (config == null)
                return;

            if (string.IsNullOrWhiteSpace(config.Planid) ||
                string.IsNullOrWhiteSpace(config.PeriodID) ||
                string.IsNullOrWhiteSpace(config.ActionPeriodID))
                return;

            UpdateReminderSentFlag(
                config.Planid,
                config.PeriodID,
                config.ActionPeriodID
            );
        }

        #endregion

        #region Hidden Action - Automatica task generation
        public PXAction<ZWFTPeriodConfiguration> AutomaticaTaskGeneration;
        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Mark Reminder Sent", Visible = true)]
        protected virtual void automaticaTaskGeneration()
        {
            // Retrieve the current configuration
            ZWFTPeriodConfiguration config = PeriodConfiguration.Current;

            // Validate required fields
            if (config == null ||
                string.IsNullOrWhiteSpace(config.Planid) ||
                string.IsNullOrWhiteSpace(config.PeriodID) || 
                string.IsNullOrWhiteSpace(config.ActionPeriodID) || 
                string.IsNullOrWhiteSpace(config.ActionTaskID))
                return;

            // Check if a matching task generation detail exists
            ZWFTTaskGenerationDetail taskGenerationDetail =
                PXSelect<ZWFTTaskGenerationDetail,
                    Where<ZWFTTaskGenerationDetail.planID,
                        Equal<Required<ZWFTTaskGenerationDetail.planID>>,
                    And<ZWFTTaskGenerationDetail.periodMappingID,
                        Equal<Required<ZWFTTaskGenerationDetail.periodMappingID>>,
                    And<ZWFTTaskGenerationDetail.finPeriodID,
                        Equal<Required<ZWFTTaskGenerationDetail.finPeriodID>>,
                    And<ZWFTTaskGenerationDetail.taskID,
                        Equal<Required<ZWFTTaskGenerationDetail.taskID>>>>>>>
                .Select(this, config.Planid, config.PeriodID, config.ActionPeriodID, config.ActionTaskID);

            if (taskGenerationDetail == null)
                return;

            PXGraph graph = PXGraph.CreateInstance<PXGraph>();

            try
            {
                // Retrieve the plan configuration
                ZWFTPlanConfiguration planConfig =
                    SelectFrom<ZWFTPlanConfiguration>
                    .Where<ZWFTPlanConfiguration.planID.IsEqual<@P.AsString>>
                    .View.Select(graph, config.Planid)
                    .TopFirst;

                // Retrieve the task configuration
                ZWFTTaskConfiguration taskDetail = 
                    SelectFrom<ZWFTTaskConfiguration>
                    .Where<ZWFTTaskConfiguration.taskid.IsEqual<@P.AsString>>
                    .View.Select(graph, config.ActionTaskID)
                    .TopFirst;

                // Retrieve the period detail
                ZWFTPeriodDetail periodDetail =
                    SelectFrom<ZWFTPeriodDetail>
                    .Where<
                        ZWFTPeriodDetail.planID.IsEqual<@P.AsString>
                        .And<ZWFTPeriodDetail.finPeriodID.IsEqual<@P.AsString>>
                        .And<ZWFTPeriodDetail.periodID.IsEqual<@P.AsString>>
                    >
                    .View.Select(graph, config.Planid, config.ActionPeriodID, config.PeriodID)
                    .TopFirst;

                if (taskDetail == null)
                    return;

                // Retrieve the employee and contact details
                Contact contact = null;
                if(taskDetail.EmployeeID != null)
                {
                    EPEmployee employee =
                        PXSelect<EPEmployee,
                            Where<EPEmployee.bAccountID,
                                Equal<Required<EPEmployee.bAccountID>>>>
                        .Select(graph, taskDetail.EmployeeID);

                    if (employee != null && employee.DefContactID != null)
                    {
                        contact =
                            PXSelect<Contact,
                                Where<Contact.contactID,
                                    Equal<Required<Contact.contactID>>>>
                            .Select(graph, employee.DefContactID);
                    }
                }

                // Create a new task
                var taskGraph = PXGraph.CreateInstance<CRTaskMaint>();
                CRActivity task = taskGraph.Tasks.Insert(new CRActivity
                {
                    Subject = taskDetail.Summary,
                    OwnerID = (taskDetail.EmployeeID != null && contact != null) ? contact.ContactID : null,
                    WorkgroupID = (taskDetail.WorkgroupID != null) ? taskDetail.WorkgroupID : null,
                    UIStatus = ActivityStatusAttribute.Open,
                    StartDate = taskGenerationDetail?.TaskGenerationDate,
                    EndDate = taskGenerationDetail?.ExpectedCompletionDate,
                });

                // Extend the task with additional details
                var taskExt = task.GetExtension<CRActivityExt>();
                taskExt.UsrPlanID = taskDetail.PlanID;
                taskExt.UsrPlanName = planConfig.PlanName;
                taskExt.UsrTaskID = taskDetail.TaskID;
                taskExt.UsrSubledger = taskDetail.Subledger;
                taskExt.UsrBranchID = config.BranchID;
                taskExt.UsrTaskGenerationMethod = "Automatic";
                taskExt.UsrMappedPeriodsDisplay = periodDetail.FinPeriodFormatted;
                taskExt.UsrMappedPeriodID = periodDetail.FinPeriodID;

                taskGraph.Actions.PressSave();

                // Update the period detail to mark the task as generated
                if (periodDetail != null)
                {
                    PXDatabase.Update<ZWFTPeriodDetail>(
                        new PXDataFieldAssign<ZWFTPeriodDetail.isTaskGenerated>(true),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.planID>(PXDbType.NVarChar, periodDetail.PlanID),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.finPeriodID>(PXDbType.NVarChar, periodDetail.FinPeriodID),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.periodID>(PXDbType.NVarChar, periodDetail.PeriodID)
                    );
                }

                // Insert a transaction log for the task generation
                var txnGraph = PXGraph.CreateInstance<ZWFTTaskGenerationTransactionsMaint>();
                var txnRecord = new ZWFTTaskGenerationTransactions
                {
                    PlanID = planConfig.PlanID,
                    PlanName = planConfig.PlanName,
                    PeriodID = config.PeriodID,
                    FinPeriodID = periodDetail.FinPeriodID,
                    TaskGenerationMode = "Automatic",
                    BranchID = config.BranchID,
                    FromYear = taskGenerationDetail?.FromYear,
                    ToYear = taskGenerationDetail?.ToYear,
                    Taskid = taskDetail.TaskID,
                    TaskSummary = taskDetail.Summary,
                    WorkgroupID = taskDetail.WorkgroupID,
                    EmployeeID = taskDetail.EmployeeID,
                    StartDate = taskGenerationDetail?.TaskGenerationDate,
                    EndDate = taskGenerationDetail?.ExpectedCompletionDate,
                    PlanCreatedByID = planConfig?.CreatedByID,
                    PlanCreatedDateTime = planConfig?.CreatedDateTime,
                    FinancialPeriod = periodDetail.FinPeriodID
                };

                txnGraph.Transactions.Insert(txnRecord);
                txnGraph.Actions.PressSave();

                // Remove the task generation detail record

                if (taskGenerationDetail != null)
                {
                    PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                        new PXDataFieldRestrict<ZWFTTaskGenerationDetail.planID>(config.Planid),
                        new PXDataFieldRestrict<ZWFTTaskGenerationDetail.periodMappingID>(config.PeriodID),
                        new PXDataFieldRestrict<ZWFTTaskGenerationDetail.taskID>(config.ActionTaskID),
                        new PXDataFieldRestrict<ZWFTTaskGenerationDetail.finPeriodID>(config.ActionPeriodID)
                    );
                }
            }
            catch (Exception ex)
            {
                // Handle any exceptions that occur during the process
                throw new PXException(ex.Message);
            }
        }
        #endregion

        /// <summary>
        /// Call this method from Scheduler / Business Event / Custom Logic
        /// </summary>
        public virtual void UpdateReminderSentFlag(
     string planID,
     string periodID,
     string finPeriodID)
        {
            ZWFTPeriodDetail periodDetail =
                PXSelect<ZWFTPeriodDetail,
                    Where<ZWFTPeriodDetail.planID,
                        Equal<Required<ZWFTPeriodDetail.planID>>,
                    And<ZWFTPeriodDetail.periodID,
                        Equal<Required<ZWFTPeriodDetail.periodID>>,
                    And<ZWFTPeriodDetail.finPeriodID,
                        Equal<Required<ZWFTPeriodDetail.finPeriodID>>,
                    And<ZWFTPeriodDetail.reminderSent,
                        Equal<False>>>>>>
                .Select(this, planID, periodID, finPeriodID);


            if (periodDetail == null)
                return;

            PXCache cache = Caches[typeof(ZWFTPeriodDetail)];

            periodDetail = (ZWFTPeriodDetail)cache.CreateCopy(periodDetail);
            periodDetail.ReminderSent = true;

            cache.Update(periodDetail);
            Actions.PressSave();
        }



        #region Helper Methods

        private void UpdateHeaderDates()
        {
            var header = PeriodConfiguration.Current;
            if (header == null)
                return;

            var details = PeriodDetails.Select()
                .RowCast<ZWFTPeriodDetail>()
                .Where(d => d.Selected == true)
                .ToList();

            if (!details.Any())
            {
                header.StartDate = null;
                header.EndDate = null;
            }
            else
            {
                header.StartDate = details
                    .Where(d => d.StartDate != null)
                    .Select(d => d.StartDate.Value)
                    .Min();

                header.EndDate = details
                    .Where(d => d.EndDate != null)
                    .Select(d => d.EndDate.Value)
                    .Max();
            }

            PeriodConfiguration.Cache.Update(header);
        }

        #endregion

        #region Events

        [Obsolete]
        protected virtual void _(Events.FieldVerifying<ZWFTPeriodConfiguration.fromYear> e)
        {
            if (e.Row == null || e.NewValue == null)
                return;

            string fromYearStr = e.NewValue.ToString();

            if (!int.TryParse(fromYearStr, out int fromYear) ||
                fromYear < 1000 || fromYear > 9999)
            {
                throw new PXSetPropertyException(Messages.ValidYear);
            }

            string toYearStr = ((ZWFTPeriodConfiguration)e.Row).ToYear;

            if (!string.IsNullOrWhiteSpace(toYearStr) &&
                int.TryParse(toYearStr, out int toYear) &&
                fromYear > toYear)
            {
                throw new PXSetPropertyException(Messages.FromYearValidation);
            }
        }

        [Obsolete]
        protected virtual void _(Events.FieldVerifying<ZWFTPeriodConfiguration.toYear> e)
        {
            if (e.Row == null || e.NewValue == null)
                return;

            string toYearStr = e.NewValue.ToString();

            if (!int.TryParse(toYearStr, out int toYear) ||
                toYear < 1000 || toYear > 9999)
            {
                throw new PXSetPropertyException(Messages.ValidYear);
            }

            string fromYearStr = ((ZWFTPeriodConfiguration)e.Row).FromYear;

            if (!string.IsNullOrWhiteSpace(fromYearStr) &&
                int.TryParse(fromYearStr, out int fromYear) &&
                toYear < fromYear)
            {
                throw new PXSetPropertyException(Messages.ToYearValidation);
            }
        }

        protected virtual void _(Events.FieldUpdated<ZWFTPeriodConfiguration.fromYear> e)
        {
            var row = (ZWFTPeriodConfiguration)e.Row;
            if (row == null)
                return;

            PXUIFieldAttribute.SetError<ZWFTPeriodConfiguration.fromYear>(e.Cache, row, null);
            PXUIFieldAttribute.SetError<ZWFTPeriodConfiguration.toYear>(e.Cache, row, null);

            e.Cache.RaiseRowSelected(row);
        }

        protected virtual void _(Events.FieldUpdated<ZWFTPeriodConfiguration.toYear> e)
        {
            var row = (ZWFTPeriodConfiguration)e.Row;
            if (row == null)
                return;


            PXUIFieldAttribute.SetError<ZWFTPeriodConfiguration.toYear>(e.Cache, row, null);
            PXUIFieldAttribute.SetError<ZWFTPeriodConfiguration.fromYear>(e.Cache, row, null);

            e.Cache.RaiseRowSelected(row);
        }

        protected virtual void _(Events.RowSelected<ZWFTPeriodConfiguration> e)
        {
            if (e.Row == null)
                return;

            PXCache cache = e.Cache;
            var row = e.Row;

            bool isNew = cache.GetStatus(row) == PXEntryStatus.Inserted;

            PXUIFieldAttribute.SetEnabled(cache, row, isNew);

            PXUIFieldAttribute.SetEnabled<ZWFTPeriodConfiguration.toYear>(cache, row, true);


            bool hasSelectedPeriods = PeriodDetails.Select()
                .RowCast<ZWFTPeriodDetail>()
                .Any(d => d.Selected == true);

            bool showLoadPeriods =
                !string.IsNullOrWhiteSpace(row.FromYear) &&
                !string.IsNullOrWhiteSpace(row.ToYear);

            LoadPeriods.SetVisible(showLoadPeriods);
            LoadPeriods.SetEnabled(
                !string.IsNullOrWhiteSpace(row.FromYear) &&
                !string.IsNullOrWhiteSpace(row.ToYear)
            );

        }

        protected virtual void _(Events.RowSelected<ZWFTPeriodDetail> e)
        {
            if (e.Row == null)
                return;

            // Allow editing when header exists (new OR saved)
            PXUIFieldAttribute.SetEnabled(e.Cache, e.Row, true);
        }

        protected virtual void _(Events.RowPersisting<ZWFTPeriodConfiguration> e)
        {
            if (e.Row == null)
                return;

            if (e.Operation != PXDBOperation.Insert &&
                e.Operation != PXDBOperation.Update)
                return;

            var row = e.Row;

            // Plan required
            if (string.IsNullOrWhiteSpace(row.Planid))
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTPeriodConfiguration.planid).Name,
                    null,
                    Messages.PlanIdRequired);
            }

            // Branch required
            if (row.BranchID == null)
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTPeriodConfiguration.branchID).Name,
                    null,
                    Messages.BranchRequired);
            }

            // FromYear required
            if (string.IsNullOrWhiteSpace(row.FromYear))
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTPeriodConfiguration.fromYear).Name,
                    null,
                    Messages.FromYearRequired);
            }

            // ToYear required
            if (string.IsNullOrWhiteSpace(row.ToYear))
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTPeriodConfiguration.toYear).Name,
                    null,
                    Messages.ToYearRequired);
            }
        }

        protected virtual void _(Events.RowInserted<ZWFTPeriodDetail> e)
        {
            UpdateHeaderDates();
        }

        protected virtual void _(Events.FieldUpdated<ZWFTPeriodDetail.selected> e)
        {
            UpdateHeaderDates();
        }

        protected virtual void _(Events.RowDeleted<ZWFTPeriodDetail> e)
        {
            UpdateHeaderDates();
        }

        protected virtual void _(Events.RowPersisted<ZWFTPeriodConfiguration> e)
        {
            if (e.TranStatus != PXTranStatus.Completed)
                return;

            var row = e.Row;
            if (row == null)
                return;

            var plan = PXSelect<
                ZWFTPlanConfiguration,
                Where<ZWFTPlanConfiguration.planID,
                    Equal<Required<ZWFTPlanConfiguration.planID>>>>
                .Select(this, row.Planid)
                .RowCast<ZWFTPlanConfiguration>()
                .FirstOrDefault();

            if (plan == null)
                return;

            // Existing delete logic – unchanged
            PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.periodMappingID>(
                    PXDbType.NVarChar, row.PeriodID)
            );

            var selectedPeriods = PeriodDetails.Select()
                .RowCast<ZWFTPeriodDetail>()
                .Where(p => p.Selected == true)
                .ToList();

            if (!selectedPeriods.Any())
                return;

            var tasks = PXSelect<
                ZWFTTaskConfiguration,
                Where<ZWFTTaskConfiguration.planid,
                    Equal<Required<ZWFTTaskConfiguration.planid>>>>
                .Select(this, row.Planid)
                .RowCast<ZWFTTaskConfiguration>()
                .ToList();

            if (!tasks.Any())
                return;

            Guid? userID = PXAccess.GetUserID();
            string screenID = PXContext.GetScreenID();
            DateTime now = PXTimeZoneInfo.Now;

            using (var ts = new PXTransactionScope())
            {
                foreach (var period in selectedPeriods)
                {
                    if (period.EndDate == null)
                        continue;

                    foreach (var task in tasks)
                    {
                        DateTime genDate =
                            period.EndDate.Value.AddDays(task.DaysFromClose ?? 0);

                        if (genDate.Date < PXTimeZoneInfo.Now.Date)
                            continue;

                        // 🔹 ADDED LOGIC (only when period already generated)
                        if (period.IsTaskGenerated == true)
                        {
                            var alreadyGeneratedTasks =
                                PXSelect<
                                    ZWFTTaskGenerationTransactions,
                                    Where<
                                        ZWFTTaskGenerationTransactions.planID,
                                            Equal<Required<ZWFTTaskGenerationTransactions.planID>>,
                                        And<ZWFTTaskGenerationTransactions.financialPeriod,
                                            Equal<Required<ZWFTTaskGenerationTransactions.financialPeriod>>,
                                        And<ZWFTTaskGenerationTransactions.taskid,
                                            Equal<Required<ZWFTTaskGenerationTransactions.taskid>>>>>>
                                .Select(this, row.Planid, period.FinPeriodID, task.TaskID)
                                .RowCast<ZWFTTaskGenerationTransactions>()
                                .ToList();

                            if (alreadyGeneratedTasks.Count > 0)
                                continue;
                        }
                        // 🔹 END OF ADDED LOGIC

                        PXDatabase.Insert<ZWFTTaskGenerationDetail>(
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.planID>(row.Planid),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskID>(task.TaskID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.periodMappingID>(row.PeriodID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.finPeriodID>(period.FinPeriodID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskGenerationDate>(genDate),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.expectedCompletionDate>(
                                genDate.AddDays(task.ExpectedDuration ?? 0)),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.planStatus>(plan.Status),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdByID>(userID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdByScreenID>(screenID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdDateTime>(now),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedByID>(userID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedByScreenID>(screenID),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedDateTime>(now),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.fromYear>(row.FromYear),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.toYear>(row.ToYear),
                            new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskGenerationMode>(plan.TaskGenerationMode)
                        );
                    }
                }

                ts.Complete();
            }
        }

        protected virtual void _(Events.FieldUpdated<ZWFTPeriodDetail, ZWFTPeriodDetail.endDate> e)
        {
            if (e.Row == null || e.Row.EndDate == null)
                return;

            e.Row.TriggerDate = e.Row.EndDate.Value.AddDays(-5);
        }

        protected virtual void _(Events.RowPersisting<ZWFTPeriodDetail> e)
        {
            if (e.Row == null)
                return;

            // Auto-calculate TriggerDate if null and EndDate exists
            if (e.Row.TriggerDate == null && e.Row.EndDate != null)
            {
                e.Row.TriggerDate = e.Row.EndDate.Value.AddDays(-5);
            }
        }
        protected virtual void _(Events.RowInserting<ZWFTPeriodDetail> e)
        {
            if (e.Row == null || e.Row.EndDate == null)
                return;

            if (e.Row.TriggerDate == null)
            {
                e.Row.TriggerDate = e.Row.EndDate.Value.AddDays(-5);
            }
        }
        #endregion

    }
}
