
using PX.Common;
using PX.Data;
using System;
using System.Linq;

namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTPeriodDetailMaint : PXGraph<ZWFTPeriodDetailMaint, ZWFTPeriodDetail>
    {
        #region Views

        // Main Period Details view
        public PXSelect<ZWFTPeriodDetail> PeriodDetails;

        // Related Plan configuration for the current row
        public PXSelect<ZWFTPlanConfiguration,
            Where<ZWFTPlanConfiguration.planID, Equal<Current<ZWFTPeriodDetail.planID>>>>
            CurrentPlan;

        #endregion

    
        #region Helper Methods

        /// <param name="row">The ZWFTPeriodDetail row to update.</param>
        public void MarkReminderSent(ZWFTPeriodDetail row)
        {
            if (row == null)
                return;

            // Get the related plan
            ZWFTPlanConfiguration plan = CurrentPlan.Select(row.PlanID);
            if (plan != null && plan.TaskGenerationMode == "Manual")
            {
                row.ReminderSent = true;

                // Optional: mark task generated if needed
                // row.IsTaskGenerated = true;

                PeriodDetails.Update(row);
                this.Actions.PressSave();
            }
        }

        #endregion
    }
}
