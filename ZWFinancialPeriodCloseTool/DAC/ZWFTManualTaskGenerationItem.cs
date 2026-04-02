using PX.Data;
using PX.Objects.GL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ZWFinancialPeriodCloseTool.ZWFTManualTaskGenerationItem;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    public class ZWFTManualTaskGenerationItem : PXBqlTable, IBqlTable
    {

        #region Selected
        [PXBool]
        [PXUIField(DisplayName = "Selected")]
        public virtual bool? Selected { get; set; }
        public abstract class selected : PX.Data.BQL.BqlBool.Field<selected> { }
        #endregion

        #region PlanID
        [PXDBString(15, IsKey = true)]
        [PXUIField(DisplayName = "Plan ID")]
        public virtual string PlanID { get; set; }
        public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
        #endregion

        #region PlanName
        [PXDBString(60)]
        [PXUIField(DisplayName = "Plan Name")]
        public virtual string PlanName { get; set; }
        public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }
        #endregion

        #region GenerationMode
        [PXDBString(20)]
        [PXUIField(DisplayName = "Generation Mode")]
        public virtual string GenerationMode { get; set; }
        public abstract class generationMode : PX.Data.BQL.BqlString.Field<generationMode> { }
        #endregion

        #region PlanPeriod
        [PXDBString(20,IsKey =true)]
        [PXUIField(DisplayName = "Plan Period")]
        public virtual string PlanPeriod { get; set; }
        public abstract class planPeriod : PX.Data.BQL.BqlString.Field<planPeriod> { }
        #endregion

        #region FinPeriodId
        [PXString(20,IsKey =true)]
        [PXUIField(DisplayName = "Plan Period")]
        public virtual string FinPeriodId { get; set; }
        public abstract class finPeriodId : PX.Data.BQL.BqlString.Field<finPeriodId> { }
        #endregion

        #region ConfiguredPeriodID
        [PXDBString(20)]
        [PXUIField(DisplayName = "Configured Period")]
        public virtual string ConfiguredPeriodID { get; set; }
        public abstract class configuredPeriodID : PX.Data.BQL.BqlString.Field<configuredPeriodID> { }
        #endregion

        #region Branch
        //[PXUIField(DisplayName = "Branch")]
        [Branch(typeof(Search<Branch.branchID, Where<Branch.branchID, Equal<Current<AccessInfo.branchID>>>>), null, true, true, true, IsDetail = false, DisplayName = "Branch")]
        public virtual int? BranchID { get; set; }
        public abstract class branchID : PX.Data.BQL.BqlInt.Field<branchID> { }
        #endregion

        #region ConnectedTasks
        [PXString(10)]
        [PXUIField(DisplayName = "Connected Tasks", Enabled = false)]
        [PXDefault("View")]
        public virtual string ConnectedTasks { get; set; }
        public abstract class connectedTasks : PX.Data.BQL.BqlString.Field<connectedTasks> { }
        #endregion

        #region NoteID
        [PXNote]
        public virtual Guid? NoteID { get; set; }
        public abstract class noteID : PX.Data.BQL.BqlGuid.Field<noteID> { }
        #endregion

        #region tstamp
        [PXDBTimestamp]
        public virtual byte[] tstamp { get; set; }
        public abstract class Tstamp : PX.Data.BQL.BqlByteArray.Field<Tstamp> { }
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
    }

}
