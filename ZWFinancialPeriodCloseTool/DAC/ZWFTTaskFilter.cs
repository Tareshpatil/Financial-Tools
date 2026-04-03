using PX.Data;
using System;
using ZWFinancialPeriodCloseTool.Descriptor;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    [PXCacheName("Filter-Dac")]
    public class ZWFTTaskFilter : PXBqlTable, IBqlTable
    {
        #region PlanID
        [PXString(15)]
        [PXUIField(DisplayName = "Plan ID", Required = true)]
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
            DescriptionField = typeof(ZWFTPlanConfiguration.planName)
        )]
        public virtual string PlanID { get; set; }
        public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
        #endregion

        #region PlanName
        [PXString(100)]
        [PXUIField(DisplayName = "Plan Name", Enabled = false)]
        [PXFormula(
            typeof(
                Selector<planID, ZWFTPlanConfiguration.planName>)
        )]
        public virtual string PlanName { get; set; }
        public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }
        #endregion



        #region PeriodEndDate
        [PXDate]
        [PXUIField(DisplayName = "Period End Date", Enabled = false)]
        public virtual DateTime? PeriodEndDate { get; set; }
        public abstract class periodEndDate : PX.Data.BQL.BqlDateTime.Field<periodEndDate> { }
        #endregion

        #region TaskGenerationMode
        [PXString(1)]
        //[PXDefault(Descriptor.Constants.TaskGenerationMode.Automatic)]
        [PXUIField(DisplayName = "Task Generation Mode", Required = true)]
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

        #region TaskGenerationNote
        [PXString(255)]
        [PXUIField(DisplayName = "Note", Enabled = false)]
        public virtual string TaskGenerationNote { get; set; }
        public abstract class taskGenerationNote : PX.Data.BQL.BqlString.Field<taskGenerationNote> { }
        #endregion


    }
}
