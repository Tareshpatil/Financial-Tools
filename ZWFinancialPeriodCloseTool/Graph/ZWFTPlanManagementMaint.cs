using PX.Data;
using System.Collections;
using System.Linq;
using static PX.Objects.GL.PeriodDateSelOption;
using static ZWFinancialPeriodCloseTool.ZWFTPlanManagement;



namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTPlanManagementMaint : PXGraph<ZWFTPlanManagementMaint>
    {
        public PXSelectReadonly<ZWFTPlanManagement> Plans;

        protected virtual IEnumerable plans()

        {
            var periods = PXSelect<ZWFTPeriodDetail>
                .Select(this)
                .RowCast<ZWFTPeriodDetail>()
                .Where(p => p.Selected == true)           
                .GroupBy(p => p.PlanID)
                .ToDictionary(
                    g => g.Key,
                    g => string.Join(", ",
                        g.OrderBy(x => x.FinPeriodID)
                         .Select(x => FormatFinPeriod(x.FinPeriodID)))
                );
            var taskCounts = PXSelect<ZWFTTaskConfiguration>
               .Select(this)
               .RowCast<ZWFTTaskConfiguration>()
               .GroupBy(t => t.PlanID)
               .ToDictionary(
                   g => g.Key,
                   g => g.Count()
               );

            foreach (ZWFTPlanConfiguration plan
                in PXSelect<ZWFTPlanConfiguration>.Select(this))
            {
                

                // Get task count

                string periodsText = periods.ContainsKey(plan.PlanID)
                    ? periods[plan.PlanID]
                    : string.Empty;

                int taskCount = taskCounts.ContainsKey(plan.PlanID) ? taskCounts[plan.PlanID] : 0;

                yield return new ZWFTPlanManagement
                {
                    PlanID = plan.PlanID,
                    PlanName = plan.PlanName,
                    Status = plan.Status,
                    //ConnectedTasks = taskCount > 0 ? "View" : string.Empty,
                    ConnectedTasks = (plan.Status == "A" && taskCount > 0) ? "View" : null,
                    ConnectedPeriods = periodsText,
                };
            }
        }

        private string FormatFinPeriod(string finPeriodID)
        {
            if (string.IsNullOrEmpty(finPeriodID) || finPeriodID.Length != 6)
                return finPeriodID;

            return $"{finPeriodID.Substring(4, 2)}-{finPeriodID.Substring(0, 4)}";
        }

        protected virtual void _(Events.RowSelected<ZWFTPlanManagement> e)
        {
            var row = e.Row;
            if (row == null) return;

            bool isActive = row.Status == "A";

            ViewConnectedTasks.SetEnabled(isActive);
        }




        public PXAction<ZWFTPlanManagement> ViewPlan;

        [PXButton]
        [PXUIField(DisplayName = "View Plan", MapEnableRights = PXCacheRights.Select, MapViewRights = PXCacheRights.Select, Visible = false)]
        protected virtual IEnumerable viewPlan(PXAdapter adapter)
        {
            //var row = adapter.Get<ZWFTPlanManagement>().FirstOrDefault();
            ZWFTPlanManagement row = Plans.Current;
            if (row == null || string.IsNullOrEmpty(row.PlanID))
                return adapter.Get();

            string url = $"~/Main?ScreenId=ZWFC1010&PlanID={row.PlanID}";
            throw new PXRedirectToUrlException(
                url,
                PXBaseRedirectException.WindowMode.NewWindow,
                "View Plan"
            );
        }

        #region ViewConnectedTasks Action
        public PXAction<ZWFTPlanManagement> ViewConnectedTasks;

        [PXUIField(DisplayName = "View Tasks", MapEnableRights = PXCacheRights.Select, MapViewRights = PXCacheRights.Select)]
        [PXButton]
        protected virtual IEnumerable viewConnectedTasks(PXAdapter adapter)
        {
            //var row = Plans.Current; 
            ZWFTPlanManagement row = Plans.Current;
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