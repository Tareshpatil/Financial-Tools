using PX.Data;
using PX.Objects.GL;
using PX.Objects.GL.FinPeriods;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZWFinancialPeriodCloseTool
{
    [Serializable]
    public class ZWFTManualTaskGenerationFilter : PXBqlTable, IBqlTable
    {
        //#region FromPeriod
        //[PXDate]
        //[PXUIField(DisplayName = "From Period", Required = true)]
        //[PXDefault(typeof(AccessInfo.businessDate), PersistingCheck = PXPersistingCheck.NullOrBlank)]
        //public virtual DateTime? FromPeriod { get; set; }
        //public abstract class fromPeriod : PX.Data.BQL.BqlDateTime.Field<fromPeriod> { }
        //#endregion

        //#region ToPeriod
        //[PXDate]
        //[PXUIField(DisplayName = "To Period", Required = true)]
        //[PXDefault(typeof(AccessInfo.businessDate), PersistingCheck = PXPersistingCheck.NullOrBlank)]
        //public virtual DateTime? ToPeriod { get; set; }
        //public abstract class toPeriod : PX.Data.BQL.BqlDateTime.Field<toPeriod> { }
        //#endregionS

        #region FromYear
        [PXString]
        [PXUIField(DisplayName = "From Year", Enabled = false, Required = false, IsReadOnly = true)]
        [PXDefault(typeof(Search<MasterFinYear.year, Where<
            MasterFinYear.startDate, LessEqual<Current<AccessInfo.businessDate>>,
            And<MasterFinYear.endDate, GreaterEqual<Current<AccessInfo.businessDate>>>>>
            ))]
        public virtual string FromYear { get; set; }
        public abstract class fromYear : PX.Data.BQL.BqlString.Field<fromYear> { }
        #endregion

        #region ToYear
        [PXString]
        [PXUIField(DisplayName = "To Year", Required = true)]
        [PXSelector(typeof(
            Search<MasterFinYear.year, Where<MasterFinYear.year,
                GreaterEqual<Current<ZWFTPeriodConfiguration.fromYear>>>,
                OrderBy<Desc<MasterFinYear.year>>>
            ))]
        public virtual string ToYear { get; set; }
        public abstract class toYear : PX.Data.BQL.BqlString.Field<toYear> { }
        #endregion

    }

}
