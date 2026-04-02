using PX.Common;
using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.CR;
using PX.Objects.EP;
using PX.Objects.TX;
using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using static PX.SM.PXEmailSyncOperation;
using static PX.TM.OwnerAttribute.Owner;
using static ZWFinancialPeriodCloseTool.ZWFTTaskGenerationDetail;

namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTManualTaskGenerationProcess : PXGraph<ZWFTManualTaskGenerationProcess>
    {
        #region View
        public PXFilter<ZWFTManualTaskGenerationFilter> Filter;
        public PXCancel<ZWFTManualTaskGenerationFilter> Cancel;
        [PXFilterable]
        public PXProcessing<ZWFTManualTaskGenerationItem> Plans;
        #endregion
        public static int GeneratedTaskCount = 0;

        public ZWFTManualTaskGenerationProcess()
        {
            Plans.SetProcessAllCaption("");
            Plans.SetProcessCaption("Generate Tasks");

            // Hides / disables Process All
            Plans.SetProcessAllVisible(false);
            Plans.SetProcessVisible(false);

            Plans.SetProcessDelegate(ProcessGenerateTasks);

        }

        public PXAction<ZWFTManualTaskGenerationItem> ProcessSelectedTasks;
        [PXButton]
        [PXUIField(DisplayName = "Generate Selected Tasks")]
        protected virtual IEnumerable processSelectedTasks(PXAdapter adapter)
        {
            var selectedItems = Plans.Cache.Cached
                .Cast<ZWFTManualTaskGenerationItem>()
                .Where(x => x.Selected == true)
                .ToList();

            if (!selectedItems.Any()) 
            {
                throw new PXException("Please select at least one task to process.");
            }

            bool hasAutomatic = selectedItems.Any(x => x.GenerationMode == "Automatic");

            if (hasAutomatic)
            {
                if (Plans.Ask(
                "Are you sure?",
                "One or more selected plans use Automatic task generation and already have scheduled task generation dates. Do you want to override the schedule and generate the tasks now?",
                MessageButtons.YesNo,
                MessageIcon.Warning) != WebDialogResult.Yes)
                {
                    //: return records before exiting
                    foreach (var result in adapter.Get())
                    {
                        yield return result;
                    }
                    yield break;
                }
            }


            GeneratedTaskCount = 0;

            foreach (var item in selectedItems)
            { 
                ProcessGenerateTasks(item);
            }


            foreach (var result in adapter.Get())
            {
                yield return result;
            }
            Plans.Cache.Clear();
            Plans.Cache.ClearQueryCache();
            Plans.View.RequestRefresh();
            Filter.Cache.Clear();

            loadPlanPeriods(Filter.Current.FromYear, Filter.Current.ToYear);
            throw new PXException($"{GeneratedTaskCount} task(s) generated successfully.");
        }

        #region Delegate to generate tasks

        public static void ProcessGenerateTasks(ZWFTManualTaskGenerationItem row)
        {
            if (row == null)
                return;

            PXGraph graph = PXGraph.CreateInstance<PXGraph>();

            try
            {

                ZWFTPlanConfiguration planConfig =
               SelectFrom<ZWFTPlanConfiguration>
              .Where<ZWFTPlanConfiguration.planID.IsEqual<@P.AsString>>
              .View.Select(graph, row.PlanID)
              .TopFirst; 

                var tasks = SelectFrom<ZWFTTaskConfiguration>
                    .Where<ZWFTTaskConfiguration.planid.IsEqual<@P.AsString>>
                    .View.Select(graph, row.PlanID)
                    .RowCast<ZWFTTaskConfiguration>().ToList();

                foreach (var taskConfig in tasks)
                {
                    Contact contact = null;
                    if (taskConfig.EmployeeID != null)
                    {
                        EPEmployee employee =
                                PXSelect<
                                    EPEmployee,
                                    Where<EPEmployee.bAccountID,
                                        Equal<Required<EPEmployee.bAccountID>>>>
                                .Select(graph, taskConfig.EmployeeID);

                        if (employee != null && employee.DefContactID != null)
                        {
                            contact =
                                PXSelect<Contact,
                                    Where<Contact.contactID,
                                        Equal<Required<Contact.contactID>>>>
                                .Select(graph, employee.DefContactID);
                        }
                    }

                    /* ---------------- Create Standard Task ---------------- */

                    var taskGraph = PXGraph.CreateInstance<CRTaskMaint>();

                    CRActivity task = taskGraph.Tasks.Insert(new CRActivity
                    {
                        Subject = taskConfig.Summary,
                        OwnerID = (taskConfig.EmployeeID != null && contact.ContactID != null) ? contact.ContactID : null,
                        WorkgroupID = (taskConfig.WorkgroupID != null) ? taskConfig.WorkgroupID : null,
                        UIStatus = ActivityStatusAttribute.Open
                    });

                    var taskExt = task.GetExtension<CRActivityExt>();
                    taskExt.UsrPlanID = row.PlanID;
                    taskExt.UsrPlanName = row.PlanName;
                    taskExt.UsrTaskID = taskConfig.TaskID;
                    taskExt.UsrSubledger = taskConfig.Subledger;
                    taskExt.UsrBranchID = row.BranchID;
                    taskExt.UsrTaskGenerationMethod = row.GenerationMode;
                    taskExt.UsrMappedPeriodsDisplay = row.PlanPeriod;
                    taskExt.UsrMappedPeriodID = row.ConfiguredPeriodID;

                    taskGraph.Actions.PressSave();
                    
                    GeneratedTaskCount++;

                    /* ---------------- Update Period Detail ---------------- */

                    ZWFTPeriodDetail periodDetail =
                        SelectFrom<ZWFTPeriodDetail>
                        .Where<
                            ZWFTPeriodDetail.planID.IsEqual<@P.AsString>
                            .And<ZWFTPeriodDetail.finPeriodID.IsEqual<@P.AsString>>
                            .And<ZWFTPeriodDetail.periodID.IsEqual<@P.AsString>>
                        >
                        .View.Select(graph, row.PlanID, row.FinPeriodId, row.ConfiguredPeriodID)
                        .TopFirst;

                    ZWFTPeriodConfiguration periodConfig =
                        SelectFrom<ZWFTPeriodConfiguration>
                        .Where<ZWFTPeriodConfiguration.periodID.IsEqual<@P.AsString>>
                        .View.Select(graph, row.ConfiguredPeriodID)
                        .TopFirst;

                    if (periodDetail != null)
                    {
                        PXDatabase.Update<ZWFTPeriodDetail>(
                        new PXDataFieldAssign<ZWFTPeriodDetail.isTaskGenerated>(true),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.planID>(PXDbType.NVarChar, row.PlanID),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.finPeriodID>(PXDbType.NVarChar, row.FinPeriodId),
                        new PXDataFieldRestrict<ZWFTPeriodDetail.periodID>(PXDbType.NVarChar, row.ConfiguredPeriodID)
);
                    }

                    /* ---------------- Insert Transaction Log ---------------- */

                    var txnGraph = PXGraph.CreateInstance<ZWFTTaskGenerationTransactionsMaint>();

                    var txnRecord = new ZWFTTaskGenerationTransactions
                    {
                        PlanID = row.PlanID,
                        PlanName = row.PlanName,
                        PeriodID = row.ConfiguredPeriodID,
                        FinPeriodID = row.PlanPeriod,
                        TaskGenerationMode = "Manual",
                        BranchID = row.BranchID,
                        FromYear = periodConfig?.FromYear,
                        ToYear = periodConfig?.ToYear,
                        Taskid = taskConfig.TaskID,
                        TaskSummary = taskConfig.Summary,
                        WorkgroupID = taskConfig.WorkgroupID,
                        EmployeeID = taskConfig.EmployeeID,
                        StartDate = DateTime.Today,
                        EndDate = periodDetail?.EndDate,
                        PlanCreatedByID = planConfig?.CreatedByID,
                        PlanCreatedDateTime = planConfig?.CreatedDateTime,
                        FinancialPeriod = periodDetail.FinPeriodID

                    };

                    txnGraph.Transactions.Insert(txnRecord);
                    txnGraph.Actions.PressSave();

                    /* ---------------- Remove Record from Task Generation details table ---------------- */

                    ZWFTTaskGenerationDetail detail =
                                SelectFrom<ZWFTTaskGenerationDetail>
                                .Where<
                                    ZWFTTaskGenerationDetail.planID.IsEqual<@P.AsString>
                                    .And<ZWFTTaskGenerationDetail.periodMappingID.IsEqual<@P.AsString>>
                                    .And<ZWFTTaskGenerationDetail.taskID.IsEqual<@P.AsString>>
                                    .And<ZWFTTaskGenerationDetail.finPeriodID.IsEqual<@P.AsString>>
                                >
                                .View
                                .Select(graph, row.PlanID, periodDetail.PeriodID, taskConfig.TaskID, periodDetail.FinPeriodID);

                    if(detail != null)
                    {
                        PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.planID>(row.PlanID),
                                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.periodMappingID>(periodDetail.PeriodID),
                                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.taskID>(taskConfig.TaskID),
                                new PXDataFieldRestrict<ZWFTTaskGenerationDetail.finPeriodID>(periodDetail.FinPeriodID)
);
                    }

                }

                PXProcessing<ZWFTManualTaskGenerationItem>.SetInfo($"{tasks.Count()} task(s) generated successfully");
                GeneratedTaskCount = tasks.Count();
            }
            catch (Exception ex)
            {
                throw new PXException(
               
                		ex.Message);
            }
        }

        #endregion

        #region Event Handlers

        protected virtual void _(Events.FieldUpdated<ZWFTManualTaskGenerationFilter, ZWFTManualTaskGenerationFilter.toYear> e)
        {
            if (e.Row == null)
            {
                Plans.Cache.Clear();
                Plans.Cache.ClearQueryCache();
                return;
            }

            var row = (ZWFTManualTaskGenerationFilter)e.Row;

            if (string.IsNullOrEmpty(row.FromYear) || string.IsNullOrEmpty(row.ToYear))
                return;

            if (!ValidatePeriods(e.Cache, row))
                return;

            string fromYear = row.FromYear;
            string toYear = row.ToYear;

            loadPlanPeriods(fromYear, toYear);
        }


        #endregion

        #region Private Methods
        private bool ValidatePeriods(PXCache cache, ZWFTManualTaskGenerationFilter row)
        {
            // clear existing exceptions first
            cache.RaiseExceptionHandling<ZWFTManualTaskGenerationFilter.fromYear>(row, row.FromYear, null);
            cache.RaiseExceptionHandling<ZWFTManualTaskGenerationFilter.toYear>(row, row.ToYear, null);

            int fromYear = int.TryParse(row.FromYear, out fromYear) ? fromYear : 0;
            int toYear = int.TryParse(row.ToYear, out toYear) ? toYear : 0;

            if (row.ToYear != null && row.ToYear != null && fromYear > toYear)
            {
                var ex = new PXSetPropertyException(
                		// Acuminator disable once PX1050 HardcodedStringInLocalizationMethod [Justification]
                		"Invalid periods", PXErrorLevel.Error);
                cache.RaiseExceptionHandling<ZWFTManualTaskGenerationFilter.fromYear>(row, row.FromYear, ex);
                cache.RaiseExceptionHandling<ZWFTManualTaskGenerationFilter.toYear>(row, row.ToYear, ex);
                return false;
            }
            else
                return true;
        }

        private void loadPlanPeriods(string fromYear, string toYear)
        {
            Plans.Cache.Clear();
            Plans.Cache.ClearQueryCache();
            Plans.View.RequestRefresh();

            // Step 1: Fetch Task Generation Details
            var taskGenDetails =
                SelectFrom<ZWFTTaskGenerationDetail>
                .Where<
                    ZWFTTaskGenerationDetail.fromYear.IsLessEqual<@P.AsString>
                    .And<ZWFTTaskGenerationDetail.toYear.IsGreaterEqual<@P.AsString>>
                >
                .View.Select(this, toYear, fromYear)
                .RowCast<ZWFTTaskGenerationDetail>();

            Plans.Cache.Clear();
            Plans.Cache.ClearQueryCache();

            // Step 2: Populate Grid
            foreach (var tg in taskGenDetails)
            {
                // Fetch Period Configuration ONCE
                var periodConfig =
                    SelectFrom<ZWFTPeriodConfiguration>
                    .Where<ZWFTPeriodConfiguration.periodID.IsEqual<@P.AsString>>
                    .View.Select(this, tg.PeriodMappingID)
                    .TopFirst;

                if (periodConfig == null)
                    continue;

                // Fetch Period Detail for formatted period
                var periodDetail =
                    SelectFrom<ZWFTPeriodDetail>
                    .Where<
                        ZWFTPeriodDetail.planID.IsEqual<@P.AsString>
                        .And<ZWFTPeriodDetail.periodID.IsEqual<@P.AsString>>
                        .And<ZWFTPeriodDetail.finPeriodID.IsEqual<@P.AsString>>
                    >
                    .View.Select(
                        this,
                        tg.PlanID,
                        tg.PeriodMappingID,
                        tg.FinPeriodID)
                    .TopFirst;

                if (periodDetail == null)
                    continue;

                var planConfig =
                    SelectFrom<ZWFTPlanConfiguration>
                    .Where<ZWFTPlanConfiguration.planID.IsEqual<@P.AsString>>
                    .View.Select(this, tg.PlanID)
                    .TopFirst;

                if (planConfig == null)
                    continue;

                Plans.Insert(new ZWFTManualTaskGenerationItem
                {
                    Selected = false,
                    PlanID = tg.PlanID,
                    PlanName = planConfig.PlanName,
                    GenerationMode = tg.TaskGenerationMode == "M"
                        ? "Manual"
                        : "Automatic",
                    PlanPeriod = periodDetail.FinPeriodFormatted,
                    FinPeriodId = tg.FinPeriodID,
                    ConfiguredPeriodID = tg.PeriodMappingID,
                    BranchID = periodConfig.BranchID
                });
            }
        }
        #endregion

        #region ViewConnectedTasks Action
        public PXAction<ZWFTPlanManagement> ViewConnectedTasks;

        [PXUIField(DisplayName = "View Tasks", MapEnableRights = PXCacheRights.Select, MapViewRights = PXCacheRights.Select)]
        [PXButton]
        protected virtual IEnumerable viewConnectedTasks(PXAdapter adapter)
        {
            //var row = Plans.Current; 
            ZWFTManualTaskGenerationItem row = Plans.Current;
            if (row != null && !string.IsNullOrEmpty(row.PlanID))
            {
                string planID = row.PlanID;
                // Redirect to Task Configuration screen with PlanID parameter
                string url = string.Format("~/Main?ScreenId=ZWFC1020&PlanID={0}", row.PlanID);
                throw new PXRedirectToUrlException(url, PXBaseRedirectException.WindowMode.NewWindow, "View Tasks");
            }

            return adapter.Get();
        }
        #endregion

    }
}