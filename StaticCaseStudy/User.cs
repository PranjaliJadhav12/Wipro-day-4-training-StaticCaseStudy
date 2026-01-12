using System;
using System.Collections.Generic;
using System.Text;

namespace StaticCaseStudy
{
    internal class User
    {
        
        public string UserName { get; set; }

        public User(string name)
        {
            UserName = name;
            PlatformConfig.TotalUsers++;
        }

        public void DisplayUserInfo()
        {
            Console.WriteLine("User Name: " + UserName);
            Console.WriteLine("Platform Name: " + PlatformConfig.PlatformName);
            Console.WriteLine("Max Login Attempts: " + PlatformConfig.MaxLoginAttempts);
            Console.WriteLine("Discount Rate: " + PlatformConfig.GlobalDiscountRate + "%");
            Console.WriteLine();
        }
    }
}

