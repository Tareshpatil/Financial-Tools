using System;
using PX.Data;

namespace ZWFinancialPeriodCloseTool
{
  public class ZWFTPreferancesMaint : PXGraph<ZWFTPreferancesMaint, ZWFTPreferancesSetup>
  {

    public PXSave<ZWFTPreferancesSetup> Save;
    public PXCancel<ZWFTPreferancesSetup> Cancel;


    public PXSelect<ZWFTPreferancesSetup> MasterView;
    public PXSelect<ZWFTPreferancesSetup> DetailsView;


  }
}