using System;
using PX.Data;
using PX.Objects.CS;

namespace ZWFinancialPeriodCloseTool
{
  [Serializable]
  [PXCacheName("ZWFTPreferances")]
  public class ZWFTPreferancesSetup : PXBqlTable, IBqlTable
  {

    //UI Fields

    #region PlanNumberingID
        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan Numbering Sequence")]
        [PXSelector(typeof(Numbering.numberingID), DescriptionField = typeof(Numbering.descr))]
        public virtual string PlanNumberingID { get; set; }
        public abstract class planNumberingID : PX.Data.BQL.BqlString.Field<planNumberingID> { }
        #endregion

    #region TaskNumberingID
        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Task Numbering Sequence")]
        [PXSelector(typeof(Numbering.numberingID), DescriptionField = typeof(Numbering.descr))]
        public virtual string TaskNumberingID { get; set; }
        public abstract class taskNumberingID : PX.Data.BQL.BqlString.Field<taskNumberingID> { }
        #endregion

    #region PeriodNumberingID
        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Period Numbering Sequence")]
        [PXSelector(typeof(Numbering.numberingID), DescriptionField = typeof(Numbering.descr))]
        public virtual string PeriodNumberingID { get; set; }
        public abstract class periodNumberingID : PX.Data.BQL.BqlString.Field<periodNumberingID> { }
        #endregion


        //Audit Fields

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

    #region Noteid
    [PXNote()]
    public virtual Guid? Noteid { get; set; }
    public abstract class noteid : PX.Data.BQL.BqlGuid.Field<noteid> { }
    #endregion
  }
}