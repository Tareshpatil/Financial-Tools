using PX.Data;
using PX.Objects.CS;
using PX.Objects.FA;
using System;

namespace ZWFinancialPeriodCloseTool
{
  [Serializable]
  [PXCacheName("ZWFTPlanConfiguration")]
  public class ZWFTPlanConfiguration : PXBqlTable, IBqlTable
  {
    #region PlanID
        [PXDBString(15, IsUnicode = true, IsKey = true, InputMask = "")]
        [PXUIField(DisplayName = "Plan ID")]
        [PXSelector(typeof(ZWFTPlanConfiguration.planID),
            typeof(ZWFTPlanConfiguration.planID), 
            typeof(ZWFTPlanConfiguration.planName),
            typeof(ZWFTPlanConfiguration.status),
            typeof(ZWFTPlanConfiguration.createdByID),
            typeof(ZWFTPlanConfiguration.createdDateTime),
            SubstituteKey = typeof(ZWFTPlanConfiguration.planID),
            DescriptionField = typeof(ZWFTPlanConfiguration.planName)
            )]
        [AutoNumber(typeof(ZWFTPreferancesSetup.planNumberingID), typeof(AccessInfo.businessDate))]
        public virtual string PlanID { get; set; }
        public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
        #endregion

    #region PlanName
        [PXDBString(100, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan Name",Required =true)]
        [PXDefault(PersistingCheck = PXPersistingCheck.NullOrBlank)]
        public virtual string PlanName { get; set; }
        public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }
        #endregion

    #region Status
        [PXDBString(10, IsUnicode = true)]
        [PXUIField(DisplayName = "Status", Required = true)]
        [PXStringList(
            new[] { Active, Inactive },
            new[] { "Active", "Inactive" }
        )]
        [PXDefault(Active, PersistingCheck = PXPersistingCheck.NullOrBlank)]
        public virtual string Status { get; set; }
        public abstract class status : PX.Data.BQL.BqlString.Field<status> { }

        public const string Active = "A";
        public const string Inactive = "I";

        public class active : PX.Data.BQL.BqlString.Constant<active>
        {
            public active() : base(Active) { }
        }

        public class inactive : PX.Data.BQL.BqlString.Constant<inactive>
        {
            public inactive() : base(Inactive) { }
        }
        #endregion

    #region ViewTasks
    [PXDBString]
    [PXUIField(DisplayName = "View")]
    [PXDefault("View")]
    public virtual string Viewtasks { get; set; }
    public abstract class viewTasks : PX.Data.BQL.BqlString.Field<viewTasks> { }
    #endregion

    #region IsTaskConfigured
        [PXDBBool]
        [PXDefault(false)]
        [PXUIField(DisplayName = "Is Task Configured")]
        public virtual bool? IsTaskConfigured { get; set; }
        public abstract class isTaskConfigured : PX.Data.BQL.BqlBool.Field<isTaskConfigured> { }
        #endregion

    #region IsTaskGenerated
        [PXDBBool]
        [PXDefault(false)]
        [PXUIField(DisplayName = "Is Task Generated")]
        public virtual bool? IsTaskGenerated { get; set; }
        public abstract class isTaskGenerated : PX.Data.BQL.BqlBool.Field<isTaskGenerated> { }
        #endregion

    #region TaskGenerationMode
        [PXDBString(1, IsFixed = true)]
        [PXUIField(DisplayName = "Task Generation", Required = true)]
        [PXDefault(Descriptor.Constants.TaskGenerationMode.Automatic)]
        [PXStringList(
            new[] {
        Descriptor.Constants.TaskGenerationMode.Automatic,
        Descriptor.Constants.TaskGenerationMode.Manual
            },
            new[] {
        "Automatic",
        "Manual"
            }
        )]
        public virtual string TaskGenerationMode { get; set; }

        public abstract class taskGenerationMode : PX.Data.BQL.BqlString.Field<taskGenerationMode> { }
        #endregion
    
    
    //Note
    
    #region TaskGenerationNote
        [PXString]
        [PXUIField(DisplayName = "Note", Enabled = false)]
        public virtual string TaskGenerationNote { get; set; }
        public abstract class taskGenerationNote : PX.Data.BQL.BqlString.Field<taskGenerationNote> { }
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

    #region Noteid
    [PXNote()]
    public virtual Guid? Noteid { get; set; }
    public abstract class noteid : PX.Data.BQL.BqlGuid.Field<noteid> { }
    #endregion
  
  }
}