using PX.Common;
using PX.Data;
using System.Collections;
using static ZWFinancialPeriodCloseTool.Descriptor.Constants;
using static ZWFinancialPeriodCloseTool.Descriptor.Messages;

namespace ZWFinancialPeriodCloseTool
{
    public class ZWFTPlanConfigurationMaint : PXGraph<ZWFTPlanConfigurationMaint, ZWFTPlanConfiguration>
    {
        // Save action for the graph
        public PXSave<ZWFTPlanConfiguration> Save;

        // Cancel action for the graph
        public PXCancel<ZWFTPlanConfiguration> Cancel;

        // Primary data view for ZWFTPlanConfiguration
        public PXSelect<ZWFTPlanConfiguration> MasterView;

        // Setup view for ZWFTPreferancesSetup
        public PXSetup<ZWFTPreferancesSetup> Setup;

        private bool statusChangeConfirmed = false;

        #region Delete Confirmation
        // Custom Delete button with confirmation dialogs
        [PXDeleteButton(ConfirmationType = PXConfirmationType.Unspecified)]
        [PXUIField(DisplayName = "Delete")]
        protected new virtual IEnumerable Delete(PXAdapter adapter)
        {
            // Check if there is a current record and if PlanID is not empty
            if (MasterView.Current == null || string.IsNullOrEmpty(MasterView.Current.PlanID))
                return adapter.Get();

            // If the current plan has tasks configured
            if (MasterView.Current?.IsTaskConfigured == true)
            {
                // Show confirmation dialog for deleting a plan with tasks
                if (MasterView.Ask(
                    " Are you sure?",
                    "The selected plan has tasks configured and period mapped. Deleting the plan will also delete the tasks.",
                    MessageButtons.YesNo,
                    MessageIcon.Warning) == WebDialogResult.Yes)
                {
                    // Delete the current record and save changes
                    MasterView.Delete(MasterView.Current);
                    Actions.PressSave();
                }
                else
                {
                    // Return without making changes if the user cancels
                    return adapter.Get();
                }
            }
            else
            {
                // Show confirmation dialog for deleting a plan without tasks
                if (MasterView.Ask(
                   "Are you sure?",
                   "Delete the plan?",
                   MessageButtons.YesNo,
                   MessageIcon.Warning) == WebDialogResult.Yes)
                {

                    PXDatabase.Delete<ZWFTTaskGenerationDetail>(
                        new PXDataFieldRestrict<ZWFTTaskGenerationDetail.planID>(
                            PXDbType.NVarChar, MasterView.Current.PlanID)
                    );

                    PXDatabase.Delete<ZWFTPeriodConfiguration>( 
                        new PXDataFieldRestrict<ZWFTPeriodConfiguration.planid>(
                            PXDbType.NVarChar, MasterView.Current.PlanID)
                    );

                    // Delete the current record and save changes
                    MasterView.Delete(MasterView.Current);
                    Actions.PressSave();
                    throw new PXRedirectRequiredException(this, string.Empty, PXBaseRedirectException.WindowMode.Same);

                }
                else
                {
                    // Return without making changes if the user cancels
                    return adapter.Get();
                }
            }

            // Return the adapter after processing
            return adapter.Get();
        }
        #endregion

        #region Events
        protected virtual void _(Events.RowPersisting<ZWFTPlanConfiguration> e)
        {
            if (e.Row == null)
                return;

            if (e.Row.IsTaskConfigured == true && e.Row.Status == "I")
            {
                if (MasterView.Ask(
                    "Are you sure?",
                    "There are tasks configured for this plan, tasks cannot be generated for inactive plans.",
                    MessageButtons.OK,
                    MessageIcon.Warning
                ) == WebDialogResult.OK)
                { }
            }
        }


        protected virtual void _(Events.RowPersisting<ZWFTTaskFilter> e)
        {
            var filter = e.Row;
            if (filter == null)
                return;

            string note =
                filter.TaskGenerationMode == TaskGenerationMode.Automatic
                ? ZWFinancialPeriodCloseTool.Descriptor.Messages.AutomaticGenerationModeWarning
                : null;

            // Acuminator disable once PX1043 SavingChangesInEventHandlers [Justification]
            PXDatabase.Update<ZWFTPlanConfiguration>(
                new PXDataFieldAssign<ZWFTPlanConfiguration.taskGenerationMode>(filter.TaskGenerationMode),
                new PXDataFieldAssign<ZWFTPlanConfiguration.taskGenerationNote>(note),
                new PXDataFieldRestrict<ZWFTPlanConfiguration.planID>(
                    PXDbType.NVarChar, filter.PlanID)
            );

            // refresh UI note
            filter.TaskGenerationNote = note;
        }

        protected virtual void _(Events.RowPersisted<ZWFTPlanConfiguration> e)
        {
            if (e.TranStatus != PXTranStatus.Completed)
                return;

            PXGraph graph = PXGraph.CreateInstance<ZWFTTaskConfigurationMaint>();

            graph.GetType()
                 .GetMethod("RebuildTaskGenerationDetails",
                     System.Reflection.BindingFlags.NonPublic |
                     System.Reflection.BindingFlags.Instance)
                 ?.Invoke(graph, new object[] { e.Row.PlanID });
        }


        #endregion
    }
}