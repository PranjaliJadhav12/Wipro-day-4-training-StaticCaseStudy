// See https://aka.ms/new-console-template for more information


using System;
using StaticCaseStudy;


class Program
{
    static void Main()
    {
        // Step 1: Initialize static properties
        PlatformConfig.PlatformName = "Great Learning";
        PlatformConfig.MaxLoginAttempts = 3;
        PlatformConfig.GlobalDiscountRate = 20.0;
        PlatformConfig.TotalUsers = 0;

        // Step 2: Create users
        User u1 = new User("Pranjali");
        User u2 = new User("Aditi");

        // Step 3: Display details
        u1.DisplayUserInfo();
        u2.DisplayUserInfo();

        // Step 4: Show total users
        Console.WriteLine("Total Registered Users: " + PlatformConfig.TotalUsers);
    }
}
