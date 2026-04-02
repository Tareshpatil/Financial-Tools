using PX.Data;
using System;
using ZWFinancialPeriodCloseTool;

[Serializable]
[PXCacheName("ZWFT Period Detail")]
public class ZWFTPeriodDetail : PXBqlTable, IBqlTable
{
    #region DetailID
    [PXDBIdentity(IsKey = true)]
    public int? DetailID { get; set; }
    public abstract class detailID : PX.Data.BQL.BqlInt.Field<detailID> { }
    #endregion

    #region PeriodID
    [PXDBString(15, IsUnicode = true)]
    [PXDBDefault(typeof(ZWFTPeriodConfiguration.periodID))]
    [PXUIField(DisplayName = "Period ID", Enabled = false)]
    [PXParent(typeof(Select<
        ZWFTPeriodConfiguration,
        Where<ZWFTPeriodConfiguration.periodID,
            Equal<Current<ZWFTPeriodDetail.periodID>>>>
    ),
        LeaveChildren = false
        )]
    public virtual string PeriodID { get; set; }
    public abstract class periodID : PX.Data.BQL.BqlString.Field<periodID> { }
    #endregion

    #region Selected
    [PXDBBool]
    [PXUIField(DisplayName = "Select")]
    public bool? Selected { get; set; }
    public abstract class selected : PX.Data.BQL.BqlBool.Field<selected> { }
    #endregion

    #region FinPeriodID
    [PXDBString(6, IsFixed = true)]
    [PXUIField(DisplayName = "Financial Periods")]
    public string FinPeriodID { get; set; }
    public abstract class finPeriodID : PX.Data.BQL.BqlString.Field<finPeriodID> { }
    #endregion

    #region FinPeriodFormatted
    [PXString(7, IsUnicode = true)]
    [PXUIField(DisplayName = "Financial Periods")]
    public virtual string FinPeriodFormatted
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FinPeriodID) || FinPeriodID.Length != 6)
                return FinPeriodID;

            return $"{FinPeriodID.Substring(0, 4)}-{FinPeriodID.Substring(4, 2)}";
        }
    }
    public abstract class finPeriodFormatted : PX.Data.BQL.BqlString.Field<finPeriodFormatted> { }
    #endregion

    #region StartDate
    [PXDBDate]
    [PXUIField(DisplayName = "Start Date")]
    public DateTime? StartDate { get; set; }
    public abstract class startDate : PX.Data.BQL.BqlDateTime.Field<startDate> { }
    #endregion

    #region EndDate
    [PXDBDate]
    [PXUIField(DisplayName = "End Date")]
    public DateTime? EndDate { get; set; }
    public abstract class endDate : PX.Data.BQL.BqlDateTime.Field<endDate> { }
    #endregion


    #region Description
    [PXDBString(60)]
    [PXUIField(DisplayName = "Description")]
    public string Description { get; set; }
    public abstract class description : PX.Data.BQL.BqlString.Field<description> { }
    #endregion

    //Hidden fields..

    #region PlanID
    [PXDBString(255, IsUnicode = true)]
    [PXUIField(DisplayName = "Plan ID", Enabled = false)]
    [PXDBDefault(typeof(ZWFTPeriodConfiguration.planid))]
    public virtual string PlanID { get; set; }
    public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }
    #endregion

    #region ReminderSent
    [PXDBBool]
    [PXDefault(false)]
    [PXUIField(DisplayName = "Reminder Sent")]
    public virtual bool? ReminderSent { get; set; }
    public abstract class reminderSent : PX.Data.BQL.BqlBool.Field<reminderSent> { }
    #endregion

    #region TriggerDate
    public abstract class triggerDate : PX.Data.BQL.BqlDateTime.Field<triggerDate> { }

    [PXDBDate]
    [PXUIField(DisplayName = "Trigger Date")]
    public virtual DateTime? TriggerDate { get; set; }
    #endregion

    #region IsTaskGenerated
    [PXDBBool]
    [PXDefault(false)]
    [PXUIField(DisplayName = "Is Task Generated")]
    public virtual bool? IsTaskGenerated { get; set; }
    public abstract class isTaskGenerated : PX.Data.BQL.BqlBool.Field<isTaskGenerated> { }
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
