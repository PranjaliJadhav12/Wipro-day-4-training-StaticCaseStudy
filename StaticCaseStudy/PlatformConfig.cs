using System;
using System.Collections.Generic;
using System.Text;

namespace StaticCaseStudy
{
    class PlatformConfig
    {
        public static string PlatformName { get; set; }
        public static int MaxLoginAttempts { get; set; }
        public static int TotalUsers { get; set; }
        public static double GlobalDiscountRate { get; set; }
    }
}
