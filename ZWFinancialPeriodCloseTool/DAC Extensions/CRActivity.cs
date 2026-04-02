using PX.Data;

namespace PX.Objects.CR
{
  public class CRActivityExt : PXCacheExtension<PX.Objects.CR.CRActivity>
  {
        #region UsrTaskID
        [PXDBString(30)]
        [PXUIField(DisplayName = "Task ID", Enabled = false)]
        public string UsrTaskID { get; set; }
        public abstract class usrTaskID : PX.Data.BQL.BqlString.Field<usrTaskID> { }
        #endregion

        #region UsrPlanID
        [PXDBString(30, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan ID", Enabled = false)]
        public string UsrPlanID { get; set; }
        public abstract class usrPlanID : PX.Data.BQL.BqlString.Field<usrPlanID> { }
        #endregion

        #region UsrPlanName
        [PXDBString(100, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan Name", Enabled = false)]
        public string UsrPlanName { get; set; }
        public abstract class usrPlanName : PX.Data.BQL.BqlString.Field<usrPlanName> { }
        #endregion

        #region UsrSubledger
        [PXDBString(30, IsUnicode = true)]
        [PXUIField(DisplayName = "Subledger", Enabled = false)]
        public string UsrSubledger { get; set; }
        public abstract class usrSubledger : PX.Data.BQL.BqlString.Field<usrSubledger> { }
        #endregion

        #region UsrBranchID
        [PXDBInt]
        [PXUIField(DisplayName = "Branch", Enabled = false)]
        [PXSelector(
            typeof(Search<PX.Objects.GL.Branch.branchID>),
            SubstituteKey = typeof(PX.Objects.GL.Branch.branchCD),
            DescriptionField = typeof(PX.Objects.GL.Branch.acctName)
        )]
        public int? UsrBranchID { get; set; }
        public abstract class usrBranchID : PX.Data.BQL.BqlInt.Field<usrBranchID> { }
        #endregion

        #region UsrTaskGenerationMethod
        [PXDBString(20, IsUnicode = true)]
        [PXUIField(DisplayName = "Task Generation Method", Enabled = false)]
        public string UsrTaskGenerationMethod { get; set; }
        public abstract class usrTaskGenerationMethod : PX.Data.BQL.BqlString.Field<usrTaskGenerationMethod> { }
        #endregion

        #region UsrMappedPeriodsDisplay
        [PXDBString]
        [PXUIField(DisplayName = "Mapped Periods", Enabled = false)]
        public string UsrMappedPeriodsDisplay { get; set; }
        public abstract class usrMappedPeriodsDisplay : PX.Data.BQL.BqlString.Field<usrMappedPeriodsDisplay> { }
        #endregion

        #region UsrMappedPeriodID
        [PXDBString]
        [PXUIField(DisplayName = "Mapped Periods", Enabled = false)]
        public string UsrMappedPeriodID { get; set; }
        public abstract class usrMappedPeriodID : PX.Data.BQL.BqlString.Field<usrMappedPeriodID> { }
        #endregion


    }
}