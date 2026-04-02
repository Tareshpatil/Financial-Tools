using PX.Data;
using System;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    [PXCacheName("ZWFT Task Generation Detail")]
    public class ZWFTTaskGenerationDetail : PXBqlTable, IBqlTable
    {
        #region RefNbr
        [PXDBIdentity(IsKey = true)]
        public virtual int? RefNbr { get; set; }
        public abstract class refNbr : PX.Data.BQL.BqlInt.Field<refNbr> { }
        #endregion

        #region PlanID
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan ID")]
        public virtual string PlanID { get; set; }
        public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
        #endregion

        #region TaskID
        [PXDBString(20, IsUnicode = true)]
        [PXUIField(DisplayName = "Task ID")]
        public virtual string TaskID { get; set; }
        public abstract class taskID : PX.Data.BQL.BqlString.Field<taskID> { }
        #endregion

        #region PeriodMappingID
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Period Mapping ID")]
        public virtual string PeriodMappingID { get; set; }
        public abstract class periodMappingID : PX.Data.BQL.BqlString.Field<periodMappingID> { }
        #endregion

        #region FinPeriodID
        [PXDBString(6, IsFixed = true)]
        [PXUIField(DisplayName = "Financial Period")]
        public virtual string FinPeriodID { get; set; }
        public abstract class finPeriodID : PX.Data.BQL.BqlString.Field<finPeriodID> { }
        #endregion

        #region TaskGenerationDate
        [PXDBDate]
        [PXUIField(DisplayName = "Task Generation Date")]
        public virtual DateTime? TaskGenerationDate { get; set; }
        public abstract class taskGenerationDate : PX.Data.BQL.BqlDateTime.Field<taskGenerationDate> { }
        #endregion

        #region ExpectedCompletionDate
        [PXDBDate]
        [PXUIField(DisplayName = "Expected Completion Date")]
        public virtual DateTime? ExpectedCompletionDate { get; set; }
        public abstract class expectedCompletionDate : PX.Data.BQL.BqlDateTime.Field<expectedCompletionDate> { }
        #endregion

        #region PlanStatus
        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan Status")]
        public virtual string PlanStatus { get; set; }
        public abstract class planStatus : PX.Data.BQL.BqlString.Field<planStatus> { }
        #endregion

        #region TaskGenerationMode
        [PXDBString(20, IsUnicode = true, InputMask = "")]
        [PXUIField(DisplayName = "Task Generation Mode")]
        public virtual string TaskGenerationMode { get; set; }
        public abstract class taskGenerationMode : PX.Data.BQL.BqlString.Field<taskGenerationMode> { }
        #endregion

        #region FromYear
        [PXDBString(5, IsUnicode = true, InputMask = "")]
        [PXUIField(DisplayName = "From Year")]
        public virtual string FromYear { get; set; }
        public abstract class fromYear : PX.Data.BQL.BqlString.Field<fromYear> { }
        #endregion

        #region ToYear
        [PXDBString(5, IsUnicode = true, InputMask = "")]
        [PXUIField(DisplayName = "To Year")]
        public virtual string ToYear { get; set; }
        public abstract class toYear : PX.Data.BQL.BqlString.Field<toYear> { }
        #endregion

        // ---- Audit Fields (exactly as requested)

        #region Noteid
        [PXNote]
        public virtual Guid? Noteid { get; set; }
        public abstract class noteid : PX.Data.BQL.BqlGuid.Field<noteid> { }
        #endregion

        #region CreatedByID
        [PXDBCreatedByID]
        public virtual Guid? CreatedByID { get; set; }
        public abstract class createdByID : PX.Data.BQL.BqlGuid.Field<createdByID> { }
        #endregion

        #region CreatedByScreenID
        [PXDBCreatedByScreenID]
        public virtual string CreatedByScreenID { get; set; }
        public abstract class createdByScreenID : PX.Data.BQL.BqlString.Field<createdByScreenID> { }
        #endregion

        #region CreatedDateTime
        [PXDBCreatedDateTime]
        public virtual DateTime? CreatedDateTime { get; set; }
        public abstract class createdDateTime : PX.Data.BQL.BqlDateTime.Field<createdDateTime> { }
        #endregion

        #region LastModifiedByID
        [PXDBLastModifiedByID]
        public virtual Guid? LastModifiedByID { get; set; }
        public abstract class lastModifiedByID : PX.Data.BQL.BqlGuid.Field<lastModifiedByID> { }
        #endregion

        #region LastModifiedByScreenID
        [PXDBLastModifiedByScreenID]
        public virtual string LastModifiedByScreenID { get; set; }
        public abstract class lastModifiedByScreenID : PX.Data.BQL.BqlString.Field<lastModifiedByScreenID> { }
        #endregion

        #region LastModifiedDateTime
        [PXDBLastModifiedDateTime]
        public virtual DateTime? LastModifiedDateTime { get; set; }
        public abstract class lastModifiedDateTime : PX.Data.BQL.BqlDateTime.Field<lastModifiedDateTime> { }
        #endregion

        #region Tstamp
        [PXDBTimestamp]
        public virtual byte[] Tstamp { get; set; }
        public abstract class tstamp : PX.Data.BQL.BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
