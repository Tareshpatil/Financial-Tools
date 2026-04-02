using PX.Data;
using PX.Objects.CS;
using PX.Objects.GL;
using PX.Objects.GL.FinPeriods;
using System;

using static ZWFinancialPeriodCloseTool.Descriptor.Constants;
using static ZWFinancialPeriodCloseTool.ZWFTPeriodConfiguration;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    [PXCacheName("ZWFTPeriodConfiguration")]
    public class ZWFTPeriodConfiguration : PXBqlTable, IBqlTable
    {
        //Primary Key

        #region RefNbr
        [PXDBIdentity()]
        public virtual int? RefNbr { get; set; }
        public abstract class refNbr : PX.Data.BQL.BqlInt.Field<refNbr> { }

        #endregion

        //UI Fields

        #region PeriodID
        [PXDBString(15, IsUnicode = true, IsKey = true, InputMask = "")]
        [PXUIField(DisplayName = "Plan-Period Mapping ID")]
        [PXDefault()]
        [PXSelector(typeof(ZWFTPeriodConfiguration.periodID),
            typeof(ZWFTPeriodConfiguration.periodID),
            typeof(ZWFTPeriodConfiguration.planid),
            typeof(ZWFTPeriodConfiguration.branchID),
          
            SubstituteKey = typeof(ZWFTPeriodConfiguration.periodID),
            DescriptionField = typeof(ZWFTPeriodConfiguration.planName)
            )]
        [AutoNumber(typeof(ZWFTPreferancesSetup.periodNumberingID), typeof(AccessInfo.businessDate))]
        public virtual string PeriodID { get; set; }
        public abstract class periodID : PX.Data.BQL.BqlString.Field<periodID> { }
        #endregion

        #region BranchID

        [Branch(typeof(Search<Branch.branchID, Where<Branch.branchID,
            Equal<Current<AccessInfo.branchID>>>>),
            IsDetail = false, DisplayName = "Branch",
            Visibility = PXUIVisibility.Visible
            )]
        public virtual int? BranchID { get; set; }
        public abstract class branchID : PX.Data.BQL.BqlInt.Field<branchID> { }

        #endregion

        #region Planid
        [PXDBString(15, IsUnicode = true, InputMask = "")]
        [PXUIField(DisplayName = "Plan Id", Required = true)]
        [PXSelector(
            typeof(Search<
                ZWFTPlanConfiguration.planID,
                Where<ZWFTPlanConfiguration.status,
                    Equal<Descriptor.Constants.planStatusActive>>>),
            typeof(ZWFTPlanConfiguration.planID),
            typeof(ZWFTPlanConfiguration.planName),
            typeof(ZWFTPlanConfiguration.createdByID),
            typeof(ZWFTPlanConfiguration.createdDateTime),
            SubstituteKey = typeof(ZWFTPlanConfiguration.planID),
            DescriptionField = typeof(ZWFTPlanConfiguration.planName),
            Filterable = true
        )]
        public virtual string Planid { get; set; }
        public abstract class planid : PX.Data.BQL.BqlString.Field<planid> { }
        #endregion

        #region PlanName
        [PXDBString(100, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan Name")]
        [PXFormula(typeof(Selector<planid, ZWFTPlanConfiguration.planName>))]
        public virtual string PlanName { get; set; }
        public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }
        #endregion

        #region FromYear
        [PXDBString(4)]
        [PXUIField(DisplayName = "From Year", Enabled = false, Required = false, IsReadOnly = true)]
        [PXDefault(typeof(Search<MasterFinYear.year, Where<
            MasterFinYear.startDate, LessEqual<Current<AccessInfo.businessDate>>,
            And<MasterFinYear.endDate, GreaterEqual<Current<AccessInfo.businessDate>>>>>
            ))]
        public virtual string FromYear { get; set; }
        public abstract class fromYear : PX.Data.BQL.BqlString.Field<fromYear> { }
        #endregion

        #region ToYear
        [PXDBString(4)]
        [PXUIField(DisplayName = "To Year", Required = true)]
        [PXSelector(typeof(
            Search< MasterFinYear.year,Where<MasterFinYear.year,
                GreaterEqual<Current<ZWFTPeriodConfiguration.fromYear>>>,
                OrderBy<Desc<MasterFinYear.year>>>
            ))]
        public virtual string ToYear { get; set; }
        public abstract class toYear : PX.Data.BQL.BqlString.Field<toYear> { }
        #endregion


        //Hidden

        //#region Status
        //[PXDBString(10, IsUnicode = true)]
        //[PXUIField(DisplayName = "Status")]
        //[PXStringList(
        //    new[] { Active, Inactive },
        //    new[] { "Active", "Inactive" }
        //)]
        //[PXDefault(Inactive, PersistingCheck = PXPersistingCheck.NullOrBlank)]
        //public virtual string Status { get; set; }
        //public abstract class status : PX.Data.BQL.BqlString.Field<status> { }

        //public const string Active = "A";
        //public const string Inactive = "I";

        //public class active : PX.Data.BQL.BqlString.Constant<active>
        //{
        //    public active() : base(Active) { }
        //}

        //public class inactive : PX.Data.BQL.BqlString.Constant<inactive>
        //{
        //    public inactive() : base(Inactive) { }
        ////}
        //#endregion

        #region StartDate
        [PXDBDate]
        [PXUIField(DisplayName = "Start Date", Enabled = false)]
        public virtual DateTime? StartDate { get; set; }
        public abstract class startDate : PX.Data.BQL.BqlDateTime.Field<startDate> { }
        #endregion

        #region EndDate
        [PXDBDate]
        [PXUIField(DisplayName = "End Date", Enabled = false)]
        public virtual DateTime? EndDate { get; set; }
        public abstract class endDate : PX.Data.BQL.BqlDateTime.Field<endDate> { }
        #endregion

        #region ActionPeriodID
        [PXDBString]
        [PXUIField(DisplayName = "Financial Periods")]
        public string ActionPeriodID { get; set; }
        public abstract class actionPeriodID : PX.Data.BQL.BqlString.Field<actionPeriodID> { }
        #endregion


        #region ActionTaskID
        [PXString]
        [PXUIField(DisplayName = "Task id", Visible =false)]
        public string ActionTaskID { get; set; }
        public abstract class actionTaskID : PX.Data.BQL.BqlString.Field<actionTaskID> { }
        #endregion


        //Audit Fields

        #region Noteid
        [PXNote()]
        public virtual Guid? Noteid { get; set; }
        public abstract class noteid : PX.Data.BQL.BqlGuid.Field<noteid> { }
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
