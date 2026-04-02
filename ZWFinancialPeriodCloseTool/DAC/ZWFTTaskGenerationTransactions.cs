using PX.Data;
using System;
using static ZWFinancialPeriodCloseTool.ZWFTTaskGenerationTransactions;

namespace ZWFinancialPeriodCloseTool
{
  [Serializable]
  [PXCacheName("ZWTaskGenerationTransactions")]
  public class ZWFTTaskGenerationTransactions : PXBqlTable, IBqlTable
  {
        #region RefNbr
        [PXDBIdentity(IsKey = true)]
        [PXUIField(DisplayName = "Ref Nbr", Enabled = false, Visible = false)]
        public virtual int? RefNbr { get; set; }
        public abstract class refNbr : PX.Data.BQL.BqlInt.Field<refNbr> { }
        #endregion

        #region PlanID
        [PXDBString(50, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Planid")]
    public virtual string PlanID { get; set; }
    public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
    #endregion

    #region PlanName
    [PXDBString(255, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Plan Name")]
    public virtual string PlanName { get; set; }
    public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }
    #endregion

    #region PeriodID
    [PXDBString(10, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Period ID")]
    public virtual string PeriodID { get; set; }
    public abstract class periodID : PX.Data.BQL.BqlString.Field<periodID> { }
        #endregion

        #region FinPeriodID (Formatted)
        [PXDBString(10, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Fin Period ID")]
    public virtual string FinPeriodID { get; set; }
    public abstract class finPeriodID : PX.Data.BQL.BqlString.Field<finPeriodID> { }
        #endregion

        #region FinancialPeriod
        [PXDBString(6, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Fin Period ID")]
    public virtual string FinancialPeriod { get; set; }
    public abstract class financialPeriod : PX.Data.BQL.BqlString.Field<financialPeriod> { }
    #endregion



    #region TaskGenerationMode
    [PXDBString(30, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Task Generation Mode")]
    public virtual string TaskGenerationMode { get; set; }
    public abstract class taskGenerationMode : PX.Data.BQL.BqlString.Field<taskGenerationMode> { }
        #endregion

    #region BranchID
    [PXDBInt]
    [PXUIField(DisplayName = "Branch ID")]
    public virtual int? BranchID { get; set; }
    public abstract class branchID : PX.Data.BQL.BqlString.Field<branchID> { }
    #endregion

    #region FromYear
    [PXDBString(4, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "From Year")]
    public virtual string FromYear { get; set; }
    public abstract class fromYear : PX.Data.BQL.BqlString.Field<fromYear> { }
    #endregion

    #region ToYear
    [PXDBString(4, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "To Year")]
    public virtual string ToYear { get; set; }
    public abstract class toYear : PX.Data.BQL.BqlString.Field<toYear> { }
    #endregion

    #region Taskid
    [PXDBString(50, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Taskid")]
    public virtual string Taskid { get; set; }
    public abstract class taskid : PX.Data.BQL.BqlString.Field<taskid> { }
    #endregion

    #region TaskSummary
    [PXDBString(500, IsUnicode = true, InputMask = "")]
    [PXUIField(DisplayName = "Summary")]
    public virtual string TaskSummary { get; set; }
    public abstract class taskSummary : PX.Data.BQL.BqlString.Field<taskSummary> { }
    #endregion

    #region WorkgroupID
    [PXDBInt]
    [PXUIField(DisplayName = "Workgroup ID")]
    public virtual int? WorkgroupID { get; set; }
    public abstract class workgroupID : PX.Data.BQL.BqlString.Field<workgroupID> { }
    #endregion

    #region EmployeeID
    [PXDBInt]
    [PXUIField(DisplayName = "Employee ID")]
    public virtual int ?EmployeeID { get; set; }
    public abstract class employeeID : PX.Data.BQL.BqlString.Field<employeeID> { }
    #endregion

    #region StartDate
    [PXDBDate()]
    [PXUIField(DisplayName = "Start Date")]
    public virtual DateTime? StartDate { get; set; }
    public abstract class startDate : PX.Data.BQL.BqlDateTime.Field<startDate> { }
    #endregion

    #region EndDate
    [PXDBDate()]
    [PXUIField(DisplayName = "End Date")]
    public virtual DateTime? EndDate { get; set; }
    public abstract class endDate : PX.Data.BQL.BqlDateTime.Field<endDate> { }
        #endregion

        #region PlanCreatedByID
        [PXDBGuid]
        [PXUIField(DisplayName = "Plan Created By")]
        [PXSelector(typeof(Search<PX.SM.Users.pKID>),
            SubstituteKey = typeof(PX.SM.Users.username),
            DescriptionField = typeof(PX.SM.Users.fullName))]
        public virtual Guid? PlanCreatedByID { get; set; }
        public abstract class planCreatedByID : PX.Data.BQL.BqlGuid.Field<planCreatedByID> { }
        #endregion

        #region PlanCreatedDateTime
        [PXDBDate]
        [PXUIField(DisplayName = "Plan Creation Date")]
        public virtual DateTime? PlanCreatedDateTime { get; set; }
        public abstract class planCreatedDateTime : PX.Data.BQL.BqlDateTime.Field<planCreatedDateTime> { }
        #endregion


        #region CreatedByID
        [PXDBCreatedByID()]
    public virtual Guid? CreatedByID { get; set; }
    public abstract class createdByID : PX.Data.BQL.BqlGuid.Field<createdByID> { }
    #endregion

    #region CreatedByScreenID
    [PXDBCreatedByScreenID()]
    public virtual string CreatedByScreenID { get; set; }
    public abstract class createdByScreenID : PX.Data.BQL.BqlString.Field<createdByScreenID> { }
    #endregion

    #region CreatedDateTime
    [PXDBCreatedDateTime()]
    public virtual DateTime? CreatedDateTime { get; set; }
    public abstract class createdDateTime : PX.Data.BQL.BqlDateTime.Field<createdDateTime> { }
    #endregion

    #region LastModifiedByID
    [PXDBLastModifiedByID()]
    public virtual Guid? LastModifiedByID { get; set; }
    public abstract class lastModifiedByID : PX.Data.BQL.BqlGuid.Field<lastModifiedByID> { }
    #endregion

    #region LastModifiedByScreenID
    [PXDBLastModifiedByScreenID()]
    public virtual string LastModifiedByScreenID { get; set; }
    public abstract class lastModifiedByScreenID : PX.Data.BQL.BqlString.Field<lastModifiedByScreenID> { }
    #endregion

    #region LastModifiedDateTime
    [PXDBLastModifiedDateTime()]
    public virtual DateTime? LastModifiedDateTime { get; set; }
    public abstract class lastModifiedDateTime : PX.Data.BQL.BqlDateTime.Field<lastModifiedDateTime> { }
    #endregion

    #region Tstamp
    [PXDBTimestamp()]
    [PXUIField(DisplayName = "Tstamp")]
    public virtual byte[] Tstamp { get; set; }
    public abstract class tstamp : PX.Data.BQL.BqlByteArray.Field<tstamp> { }
    #endregion
  }
}