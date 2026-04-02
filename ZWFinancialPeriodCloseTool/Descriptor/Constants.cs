using PX.Data;
using PX.Data.BQL;

namespace ZWFinancialPeriodCloseTool.Descriptor
{
    public static class Constants
    {

        //Task Generation Mode Constants
        public static class TaskGenerationMode
        {
            public const string Automatic = "A";
            public const string Manual = "M";

            public class automatic : PX.Data.BQL.BqlString.Constant<automatic>
            {
                public automatic() : base(Automatic) { }
            }

            public class manual : PX.Data.BQL.BqlString.Constant<manual>
            {
                public manual() : base(Manual) { }
            }
        }



        //Plan Configuration Screen Constants
        public const string PlanStatusActive = "A";

        public class planStatusActive : BqlString.Constant<planStatusActive>
        {
            public planStatusActive() : base(PlanStatusActive) { }
        }


        //Task Configuration Screen Constants
        public const string AP = "AP";
        public const string AR = "AR";
        public const string IN = "IN";
        public const string CA = "CA";
        public const string FA = "FA";
       

       
        public class ap : PX.Data.BQL.BqlString.Constant<ap>
        {
            public ap() : base(AP) { }
        }

        public class ar : PX.Data.BQL.BqlString.Constant<ar>
        {
            public ar() : base(AR) { }
        }

        public class @in : PX.Data.BQL.BqlString.Constant<@in>
        {
            public @in() : base(IN) { }
        }

        public class ca : PX.Data.BQL.BqlString.Constant<ca>
        {
            public ca() : base(CA) { }
        }

        public class fa : PX.Data.BQL.BqlString.Constant<fa>
        {
            public fa() : base(FA) { }
        }
        


    }
}
