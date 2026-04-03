using PX.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZWFinancialPeriodCloseTool.Descriptor
{
    [PXLocalizable()]
    public static class Messages
    {
        public const string EitherEmployeeOrWorkgroupRequired = "Either Workgroup or Employee must be selected";
        public const string PlanIdEmpty = "Please select a Plan before saving the Task.";
        public const string ExpectedDurationRequired = "Please Enter Valid Positive Expected Duration.";
        public const string DaysFromCloseRequired = "Please Enter Valid Days From Close.";
        public const string NoNegativeExpectedDuration = "Expected Duration cannot be negative.";
        public const string TaskGenerated = "Tasks for this Plan ID are already generated.";
        public const string ValidYear = "Enter a valid year in YYYY format";
        public const string FromYearValidation = "From Year should not be greater than To Year";
        public const string ToYearValidation = "To Year should be greater than From Year";
        public const string GenerationModeRequired = "Please select Task Generation Mode";
        public const string BranchRequired = "Please select Branch";
        public const string PlanIdRequired = "Please select PlanID";
        public const string FromYearRequired = "Please enter valid From Year";
        public const string ToYearRequired = "Please enter valid To Year";
        public const string AutomaticGenerationModeWarning = "Tasks will be automatically scheduled using their configuration:\n" + "Start Date = Period End Date + Days From Close,\n" + "End Date = Start Date + Expected Duration.";
        public const string SelectedPlanNotMappedToAnyPeriod = "Selected plan is not mapped to any period";


    }
}