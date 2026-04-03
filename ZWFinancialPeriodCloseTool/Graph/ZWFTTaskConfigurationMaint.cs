using PX.Common;
using PX.Data;
using PX.TM;
using System;
using System.Linq;
using ZWFinancialPeriodCloseTool.Descriptor;
using static PX.Data.PXDateAndTimeAttribute;
using Events = PX.Data.Events;
using Messages = ZWFinancialPeriodCloseTool.Descriptor.Messages;

namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTTaskConfigurationMaint : PXGraph<ZWFTTaskConfigurationMaint, ZWFTTaskFilter>
    {
        #region Views

        //Primary View
        public PXFilter<ZWFTTaskFilter> Filter;

        //Tasks View
        public PXSelect<
         ZWFTTaskConfiguration,
           Where<
             ZWFTTaskConfiguration.planid,
             Equal<Current<ZWFTTaskFilter.planID>>>> Tasks;

        public PXSelect<ZWFTTaskGenerationDetail> TaskGenerationDetails;

        //AutoNumbering View
        public PXSetup<ZWFTPreferancesSetup> Setup;

        #endregion

        #region Actions

        public PXInsert<ZWFTTaskFilter> Insert;
        public PXSave<ZWFTTaskFilter> Save;
        public PXCancel<ZWFTTaskFilter> Cancel;

        // Acuminator disable once PX1092 IncorrectAttributesOnActionHandler [Justification]
        [PXDeleteButton(ConfirmationType = PXConfirmationType.Unspecified)]
        [PXUIField(DisplayName = "Delete")]
        protected virtual System.Collections.IEnumerable Delete(PXAdapter adapter)
        {
            //Check if a Plan is actually selected
            if (Filter.Current == null || string.IsNullOrEmpty(Filter.Current.PlanID))
                return adapter.Get();

            //Confirmation Message
            if (Tasks.Ask("Confirm Deletion", "Are you sure you want to delete all tasks for this plan?", MessageButtons.YesNo, MessageIcon.Warning) == WebDialogResult.Yes)
            {
                //Loop through all tasks associated with this PlanID
                foreach (ZWFTTaskConfiguration task in Tasks.Select())
                {
                    Tasks.Delete(task);
                }

                //Force immediate Database Deletion
                this.Save.Press();

                Filter.Cache.IsDirty = false;
            }

            return adapter.Get();
        }

        public PXAction<ZWFTTaskConfiguration> ViewWorkgroup;
        [PXUIField(DisplayName = "WorkGroup", MapEnableRights = PXCacheRights.Update, MapViewRights = PXCacheRights.Select)]
        [PXButton]
        public virtual void viewWorkgroup()
        {
            var row = Tasks.Current;
            if (row?.WorkgroupID == null)
                return;

            CompanyTreeMaint graph = PXGraph.CreateInstance<CompanyTreeMaint>();

            // Load workgroup
            EPCompanyTreeMaster wg =
                PXSelect<
                    EPCompanyTreeMaster,
                    Where<EPCompanyTreeMaster.workGroupID,
                        Equal<Required<EPCompanyTreeMaster.workGroupID>>>>
                .Select(graph, row.WorkgroupID);

            if (wg == null)
                return;

            var filter = new CompanyTreeMaint.SelectedNode
            {
                WorkGroupID = wg.WorkGroupID
            };
            graph.CurrentWorkGroup.Current = wg;
            graph.CurrentWorkGroup.Current.WorkGroupID = filter.WorkGroupID;
            PXRedirectHelper.TryRedirect(
                graph,
                PXRedirectHelper.WindowMode.NewWindow
            );
        }



        #endregion

        #region Helper Methods
        private void RebuildTaskGenerationDetails(string planID)
        {
            if (string.IsNullOrEmpty(planID))
                return;

            using (PXTransactionScope ts = new PXTransactionScope())
            {
                // Existing delete logic – unchanged
                PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                    new PXDataFieldRestrict<ZWFTTaskGenerationDetail.planID>(
                        PXDbType.NVarChar, planID)
                );

                var plan = PXSelect<
                    ZWFTPlanConfiguration,
                    Where<ZWFTPlanConfiguration.planID,
                        Equal<Required<ZWFTPlanConfiguration.planID>>>>
                    .Select(this, planID)
                    .RowCast<ZWFTPlanConfiguration>()
                    .FirstOrDefault();

                if (plan == null)
                {
                    ts.Complete();
                    return;
                }

                var mappings = PXSelect<
                    ZWFTPeriodConfiguration,
                    Where<ZWFTPeriodConfiguration.planid,
                        Equal<Required<ZWFTPeriodConfiguration.planid>>>>
                    .Select(this, planID)
                    .RowCast<ZWFTPeriodConfiguration>();

                var tasks = Tasks.Select()
                                 .RowCast<ZWFTTaskConfiguration>()
                                 .ToList();

                if (!tasks.Any())
                {
                    ts.Complete();
                    return;
                }

                foreach (var mapping in mappings)
                {
                    var periods = PXSelect<
                        ZWFTPeriodDetail,
                        Where<
                            ZWFTPeriodDetail.periodID,
                                Equal<Required<ZWFTPeriodDetail.periodID>>,
                            And<ZWFTPeriodDetail.selected, Equal<True>>>>
                        .Select(this, mapping.PeriodID)
                        .RowCast<ZWFTPeriodDetail>();

                    foreach (var task in tasks)
                        foreach (var period in periods)
                        {
                            if (period.EndDate == null)
                                continue;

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
                                    .Select(this, planID, period.FinPeriodID, task.TaskID)
                                    .RowCast<ZWFTTaskGenerationTransactions>()
                                    .ToList();

                                if (alreadyGeneratedTasks.Count > 0)
                                    continue;
                            }
                            // 🔹 END OF ADDED LOGIC

                            Guid userID = PXAccess.GetUserID();
                            DateTime now = PXTimeZoneInfo.Now;
                            string screenID = PXContext.GetScreenID();

                            PXDatabase.Insert<ZWFTTaskGenerationDetail>(
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.planID>(planID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskID>(task.TaskID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.periodMappingID>(mapping.PeriodID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.finPeriodID>(period.FinPeriodID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskGenerationDate>(genDate),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.expectedCompletionDate>(
                                    genDate.AddDays(task.ExpectedDuration ?? 0)),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.planStatus>(plan.Status),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdByID>(userID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdDateTime>(now),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.createdByScreenID>(screenID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedByID>(userID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedDateTime>(now),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.lastModifiedByScreenID>(screenID),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.fromYear>(mapping.FromYear),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.toYear>(mapping.ToYear),
                                new PXDataFieldAssign<ZWFTTaskGenerationDetail.taskGenerationMode>(plan.TaskGenerationMode)
                            );
                        }
                }

                ts.Complete();
            }
        }


        public override void Persist()
        {
            base.Persist();

            if (Filter.Current?.PlanID != null)
            {
                RebuildTaskGenerationDetails(Filter.Current.PlanID);
            }

            TaskGenerationDetails.Cache.IsDirty = false;

        }

        #endregion

        #region Events

        [System.Obsolete]
        protected virtual void _(Events.FieldUpdated<ZWFTTaskFilter.taskGenerationMode> e)
        {
            if (e.Row == null) return;

            var filter = (ZWFTTaskFilter)e.Row;
            bool isAutomatic =
                filter.TaskGenerationMode ==
                Descriptor.Constants.TaskGenerationMode.Automatic;

            foreach (ZWFTTaskConfiguration task in Tasks.Select())
            {
                if (isAutomatic)
                {
                    // Expected Duration
                    if (task.ExpectedDuration == null || task.ExpectedDuration <= 0)
                    {
                        Tasks.Cache.RaiseExceptionHandling<
                            ZWFTTaskConfiguration.expectedDuration>(
                            task,
                            task.ExpectedDuration,
                            new PXSetPropertyException(
                                Messages.ExpectedDurationRequired,
                                PXErrorLevel.Error
                            )
                        );
                    }

                    // Days From Close
                    if (task.DaysFromClose == null)
                    {
                        Tasks.Cache.RaiseExceptionHandling<
                            ZWFTTaskConfiguration.daysFromClose>(
                            task,
                            task.DaysFromClose,
                            new PXSetPropertyException(
                                Messages.DaysFromCloseRequired,
                                PXErrorLevel.Error
                            )
                        );
                    }
                }
                else
                {
                    // Clear errors when switching back to Manual
                    Tasks.Cache.RaiseExceptionHandling<
                        ZWFTTaskConfiguration.expectedDuration>(
                        task, null, null);

                    Tasks.Cache.RaiseExceptionHandling<
                        ZWFTTaskConfiguration.daysFromClose>(
                        task, null, null);


                }

                Tasks.Update(task);
            }

            Tasks.View.RequestRefresh();

        }

        protected virtual void _(Events.RowSelected<ZWFTTaskFilter> e)
        {
            if (e.Row == null) return;

            bool isAutomatic =
                e.Row.TaskGenerationMode ==
                Descriptor.Constants.TaskGenerationMode.Automatic;

            // Note
            PXUIFieldAttribute.SetVisible<ZWFTTaskFilter.taskGenerationNote>(
                e.Cache, e.Row, isAutomatic);

            // Acuminator disable once PX1047 RowChangesInEventHandlersForbiddenForArgs [Justification]
            e.Row.TaskGenerationNote = isAutomatic
                ? Messages.AutomaticGenerationModeWarning
                : null;

            PXUIFieldAttribute.SetVisible<ZWFTTaskConfiguration.expectedDuration>(
                Tasks.Cache, null, isAutomatic);

            PXUIFieldAttribute.SetVisible<ZWFTTaskConfiguration.daysFromClose>(
                Tasks.Cache, null, isAutomatic);


        }

        protected virtual void _(Events.RowSelected<ZWFTTaskConfiguration> e)
        {
            if (e.Row == null)
                return;

            bool employeeFilled = e.Row.EmployeeID != null;
            bool workgroupFilled = e.Row.WorkgroupID != null;

            PXUIFieldAttribute.SetRequired<ZWFTTaskConfiguration.workgroupID>(
                e.Cache, !employeeFilled);

            PXUIFieldAttribute.SetRequired<ZWFTTaskConfiguration.employeeID>(
                e.Cache, !workgroupFilled);
        }

        protected virtual void _(Events.FieldUpdated<ZWFTTaskFilter.planID> e)
        {
            var filter = e.Row as ZWFTTaskFilter;
            if (filter == null)
                return;

            ZWFTPlanConfiguration plan =
                PXSelect<
                    ZWFTPlanConfiguration,
                    Where<ZWFTPlanConfiguration.planID,
                        Equal<Required<ZWFTPlanConfiguration.planID>>>>
                .Select(this, filter.PlanID);

            if (plan != null)
            {
                filter.TaskGenerationMode = plan.TaskGenerationMode;
                filter.TaskGenerationNote = plan.TaskGenerationMode ==
                    Descriptor.Constants.TaskGenerationMode.Automatic
                    ? plan.TaskGenerationNote
                    : null;
            }

            var mappedPeriods = PXSelect<
                ZWFTPeriodConfiguration,
                Where<ZWFTPeriodConfiguration.planid,
                    Equal<Required<ZWFTPeriodConfiguration.planid>>>>
                .Select(this, filter.PlanID)
                .RowCast<ZWFTPeriodConfiguration>()
                .ToList();

            DateTime? mappedPeriodEndDate = mappedPeriods
                .Where(x => x.EndDate != null)
                .Select(x => x.EndDate)
                .DefaultIfEmpty()
                .Max();

            e.Cache.SetValueExt<ZWFTTaskFilter.periodEndDate>(filter, mappedPeriodEndDate);

            if (!mappedPeriods.Any() && !string.IsNullOrWhiteSpace(filter.PlanID))
            {
                e.Cache.RaiseExceptionHandling<ZWFTTaskFilter.periodEndDate>(
                    filter,
                    null,
                    new PXSetPropertyException(
                        Messages.SelectedPlanNotMappedToAnyPeriod,
                        PXErrorLevel.Warning));
            }
            else
            {
                e.Cache.RaiseExceptionHandling<ZWFTTaskFilter.periodEndDate>(
                    filter,
                    mappedPeriodEndDate,
                    null);
            }
        }

        protected virtual void _(Events.RowPersisted<ZWFTTaskConfiguration> e)
        {
            if (e.TranStatus != PXTranStatus.Completed) return;

            var filter = Filter.Current;
            if (filter == null) return;

            //// Acuminator disable once PX1043 SavingChangesInEventHandlers [Justification]
            //PXDatabase.Update<ZWFTPlanConfiguration>(
            //    new PXDataFieldAssign<ZWFTPlanConfiguration.taskGenerationMode>(
            //        filter.TaskGenerationMode),
            //    new PXDataFieldRestrict<ZWFTPlanConfiguration.planID>(
            //        PXDbType.NVarChar, e.Row.PlanID)
            //);

            // Check if there are tasks connected to the plan
            bool hasTasks = PXSelect<
                ZWFTTaskConfiguration,
                Where<ZWFTTaskConfiguration.planid, Equal<Required<ZWFTTaskConfiguration.planid>>>>
                .Select(this, filter.PlanID)
                .Any();

            // Update the ZWFTPlanConfiguration table
            PXDatabase.Update<ZWFTPlanConfiguration>(
                new PXDataFieldAssign<ZWFTPlanConfiguration.taskGenerationMode>(filter.TaskGenerationMode),
                new PXDataFieldAssign<ZWFTPlanConfiguration.isTaskConfigured>(hasTasks),
                new PXDataFieldRestrict<ZWFTPlanConfiguration.planID>(PXDbType.NVarChar, e.Row.PlanID)
            );

        }


        //PlanId Insertion From Filter PlanId to Task Configuration PlanId
        protected virtual void _(Events.FieldDefaulting<ZWFTTaskConfiguration, ZWFTTaskConfiguration.planid> e)
        {
            var filter = Filter.Current;
            if (filter != null && !string.IsNullOrEmpty(filter.PlanID))
            {
                e.NewValue = filter.PlanID;
                e.Cancel = true;
            }
        }

        //All Business Validations
        protected virtual void _(Events.RowPersisting<ZWFTTaskConfiguration> e)
        {
            if (e.Row == null)
                return;

            // Plan ID required
            if (string.IsNullOrEmpty(e.Row.PlanID))
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTTaskConfiguration.planid).Name,
                    null,
                    Messages.PlanIdEmpty
                );
            }

            // Either Employee OR Workgroup required
            if (e.Row.EmployeeID == null && e.Row.WorkgroupID == null)
            {
                throw new PXRowPersistingException(
                    typeof(ZWFTTaskConfiguration.workgroupID).Name,
                    null,
                    Messages.EitherEmployeeOrWorkgroupRequired
                );
            }

            var filter = Filter.Current;
            if (filter == null)
                return;

            //// Always sync mode from filter
            e.Row.TaskGenerationMode = filter.TaskGenerationMode;

            if (filter.TaskGenerationMode == null)
            {
                throw new PXRowPersistingException(
                   typeof(ZWFTTaskConfiguration.taskGenerationMode).Name,
                   null,
                   Messages.GenerationModeRequired
               );
            }

            
            if (filter.TaskGenerationMode ==
                Descriptor.Constants.TaskGenerationMode.Automatic)
            {
                if (e.Row.ExpectedDuration == null || e.Row.ExpectedDuration < 0)
                {
                    throw new PXRowPersistingException(
                        typeof(ZWFTTaskConfiguration.expectedDuration).Name,
                        null,
                        Messages.ExpectedDurationRequired);
                }

                if (e.Row.DaysFromClose == null)
                {
                    throw new PXRowPersistingException(
                        typeof(ZWFTTaskConfiguration.daysFromClose).Name,
                        null,
                        Messages.DaysFromCloseRequired);
                }
            }


        }

        protected virtual void _(Events.RowDeleting<ZWFTTaskConfiguration> e)
        {
            if (e.Row == null)
                return;

            // Acuminator disable once PX1043 SavingChangesInEventHandlers [Justification]
            PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.taskID>(
                    PXDbType.NVarChar, e.Row.TaskID)
            );
        }


        #endregion
    }
}
