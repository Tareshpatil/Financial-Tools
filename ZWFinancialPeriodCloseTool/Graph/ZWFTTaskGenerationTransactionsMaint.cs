using PX.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZWFinancialPeriodCloseTool
 {
    public class ZWFTTaskGenerationTransactionsMaint: PXGraph<ZWFTTaskGenerationTransactionsMaint>
    {
        public PXSelect<ZWFTTaskGenerationTransactions> Transactions;
    }
}
