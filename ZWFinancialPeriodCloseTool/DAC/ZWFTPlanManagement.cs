using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PX.Data;
using System;
using PX.Data.BQL;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    [PXCacheName("Plan Summary")]
    public class ZWFTPlanManagement : PXBqlTable, IBqlTable
    {
        #region PlanID
        public abstract class planID : PX.Data.BQL.BqlString.Field<planID> { }

        [PXString(20, IsKey = true)]
        [PXUIField(DisplayName = "Plan ID")]
        public string PlanID { get; set; }
        #endregion

        
        #region PlanName
        public abstract class planName : PX.Data.BQL.BqlString.Field<planName> { }

        [PXString(100)]
        [PXUIField(DisplayName = "Plan Name")]
        public string PlanName { get; set; }
        #endregion

        #region Status
        public abstract class status : PX.Data.BQL.BqlString.Field<status> { }
        [PXString(20)]
        [PXUIField(DisplayName = "Plan Status")]
        [PXStringList(
         new string[] { "A", "I" },
         new string[] { "Active", "Inactive" })]
        public string Status { get; set; }
        #endregion

        #region ConnectedPeriods
        public abstract class connectedPeriods : PX.Data.BQL.BqlString.Field<connectedPeriods> { }
        [PXString(255, IsUnicode = true)]
        [PXUIField(DisplayName = "Mapped Periods")]
        public string ConnectedPeriods { get; set; }
        #endregion

        #region ConnectedTasks
        public abstract class connectedTasks : PX.Data.BQL.BqlString.Field<connectedTasks> { }

        [PXString(255, IsUnicode = true)]
        [PXUIField(DisplayName = "Connected Tasks", Enabled = false)]
        public virtual string ConnectedTasks { get; set; }
        #endregion

        
        
    }

}


