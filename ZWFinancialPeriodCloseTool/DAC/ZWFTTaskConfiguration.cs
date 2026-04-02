using PX.Data;
using PX.Objects.CS;
using PX.TM;
using System;


namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    [PXCacheName("ZWFTTaskConfiguration")]
    public class ZWFTTaskConfiguration : PXBqlTable, IBqlTable
    {

        //Primary Key

        #region RefNbr
        [PXDBIdentity(IsKey = true)]
        public virtual int? RefNbr { get; set; }
        public abstract class refNbr : PX.Data.BQL.BqlInt.Field<refNbr> { }
        #endregion

        //UI Fields

        #region PlanID
        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Plan ID", Enabled = false)]
        public virtual string PlanID { get; set; }
        public abstract class planid : PX.Data.BQL.BqlString.Field<planid> { }
        #endregion

        #region TaskID
        [PXDBString(20, IsUnicode = true, InputMask = "")]
        [PXDefault("<NEW>")]
        [PXUIField(DisplayName = "Task ID", Enabled = false, Visibility = PXUIVisibility.SelectorVisible)]
        [AutoNumber(typeof(ZWFTPreferancesSetup.taskNumberingID), typeof(AccessInfo.businessDate))]
        [PXCheckUnique( typeof(ZWFTTaskConfiguration.taskid), 
            IgnoreNulls = true, 
            ErrorMessage = "Task ID must be unique." 
            )]
        public virtual string TaskID { get; set; }
        public abstract class taskid : PX.Data.BQL.BqlString.Field<taskid> { }
        #endregion

        #region Summary
        [PXDBString(500, InputMask = "")]
        [PXUIField(DisplayName = "Summary", Required = true)]
        public virtual string Summary { get; set; }
        public abstract class summary : PX.Data.BQL.BqlString.Field<summary> { }
        #endregion

        #region EmployeeID
        [PXDBInt]
        [PXUIField(DisplayName = "Employee")]
        [PXSelector(
            typeof(Search2<
                PX.Objects.EP.EPEmployee.bAccountID,
                LeftJoin<PX.Objects.GL.Branch,
                    On<PX.Objects.GL.Branch.bAccountID,
                        Equal<PX.Objects.EP.EPEmployee.parentBAccountID>>>,
                Where<PX.Objects.EP.EPEmployee.vStatus,
                    Equal<PX.Objects.AP.VendorStatus.active>>>),

            // Selector columns
            typeof(PX.Objects.EP.EPEmployee.acctCD),        
            typeof(PX.Objects.EP.EPEmployee.acctName),      
            typeof(PX.Objects.EP.EPEmployee.vStatus),       
            typeof(PX.Objects.EP.EPEmployee.departmentID),  
            typeof(PX.Objects.GL.Branch.branchCD),           

            SubstituteKey = typeof(PX.Objects.EP.EPEmployee.acctCD),
            DescriptionField = typeof(PX.Objects.EP.EPEmployee.acctName)
        )]
        public virtual int? EmployeeID { get; set; }
        public abstract class employeeID : PX.Data.BQL.BqlInt.Field<employeeID> { }
        #endregion

        #region WorkgroupID
        [PXDBInt]
        [PXUIField(DisplayName = "Workgroup")]
        [PXSelector(
            typeof(Search<EPCompanyTree.workGroupID,
                Where<EPCompanyTree.parentWGID, IsNull,
                   Or<EPCompanyTree.parentWGID, Equal<Zero>>>>),
            typeof(EPCompanyTree.workGroupID),
            typeof(EPCompanyTree.description),
            SubstituteKey = typeof(EPCompanyTree.description),
            DescriptionField = typeof(EPCompanyTree.description)
        )]
        public virtual int? WorkgroupID { get; set; }
        public abstract class workgroupID : PX.Data.BQL.BqlInt.Field<workgroupID> { }
        #endregion

        #region Subledger
        [PXDBString(2, IsFixed = true)]
        [PXUIField(DisplayName = "Subledger")]
        [PXStringList(
            new[]
            {
        Descriptor.Constants.AP,
        Descriptor.Constants.AR,
        Descriptor.Constants.IN,
        Descriptor.Constants.CA,
        Descriptor.Constants.FA
            },
            new[]
            {
        "AP",
        "AR",
        "IN",
        "CA",
        "FA"
            }
        )]
        public virtual string Subledger { get; set; }
        public abstract class subledger : PX.Data.BQL.BqlString.Field<subledger> { }
        #endregion

        #region ExpectedDuration
        [PXDBInt()]
        [PXUIField(DisplayName = "Expected Duration", Required = true)]
        public virtual int? ExpectedDuration { get; set; }
        public abstract class expectedDuration : PX.Data.BQL.BqlInt.Field<expectedDuration> { }
        #endregion

        #region DaysFromClose
        [PXDBInt()]
        [PXUIField(DisplayName = "Days From Close", Required = true)]
        public virtual int? DaysFromClose { get; set; }
        public abstract class daysFromClose : PX.Data.BQL.BqlInt.Field<daysFromClose> { }
        #endregion

        #region TaskGenerationMode
        [PXDBString(1, IsFixed = true)]
        [PXUIField(DisplayName = "Task Generation Mode", Enabled = false)]
        public virtual string TaskGenerationMode { get; set; }
        public abstract class taskGenerationMode : PX.Data.BQL.BqlString.Field<taskGenerationMode> { }
        #endregion


        //Audit Fields

        #region NoteID
        [PXNote()]
        public virtual Guid? NoteId { get; set; }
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
