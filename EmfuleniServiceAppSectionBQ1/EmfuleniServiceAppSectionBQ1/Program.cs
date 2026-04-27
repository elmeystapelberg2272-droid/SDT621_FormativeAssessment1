using System;
using System.Collections.Generic;
using System.Linq;
// Elmey Nicolene Stapelberg
// Software Design & Testing with C# 
// SDT621 - Formative Assessment 1 
// Section B - Question 1
namespace EmfuleniServiceAppSectionBQ1
{
    class Program
    {
        static void Main(string[] args)
        {
            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> requests = new List<ServiceRequest>();

            // Header in Purple
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");
            Console.ResetColor();

            //  Capture Resident Details with error handling
            int resCount = GetValidInt("How many residents do you want to register? ");
            for (int i = 0; i < resCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");
                Resident r = new Resident();
                Console.Write("Name: "); r.Name = Console.ReadLine();
                Console.Write("Address: "); r.Address = Console.ReadLine();
                Console.Write("Account Number: "); r.AccountNumber = Console.ReadLine();
                r.MonthlyUsage = GetValidDouble("Monthly Utility Usage (kWh or litres): ");
                residents.Add(r);
            }

            //  Capture the  Service Requests
            int reqCount = GetValidInt("\nHow many service requests do you want to log? ");
            for (int i = 0; i < reqCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");
                ServiceRequest sr = new ServiceRequest();

                // Select the resident from the list
                int resIndex = GetValidInt($"Select resident by number (1 to {resCount}): ", 1, resCount);
                sr.Resident = residents[resIndex - 1];

                Console.Write("Request Type (e.g., Burst Pipe): "); sr.RequestType = Console.ReadLine();
                sr.PriorityLevel = GetValidInt("Priority Level (1-5): ", 1, 5);
                sr.SeverityLevel = GetValidInt("Severity Level (1-10): ", 1, 10);
                sr.EstimatedHours = GetValidDouble("Estimated Resolution Hours: ");

                requests.Add(sr);
            }

            // Process and display the reports
            foreach (var req in requests)
            {
                manager.GenerateServiceReport(req);
            }

            if (requests.Count > 0)
            {
                var highest = requests.OrderByDescending(r => manager.CalculateUrgencyScore(r)).First();

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine($"Highest priority issue: {highest.RequestType}");
                Console.WriteLine($"Resident: {highest.Resident.Name}");
                Console.WriteLine($"Service Type: {highest.RequestType}");
                Console.WriteLine($"Urgency Score: {manager.CalculateUrgencyScore(highest)}");
                Console.WriteLine($"Adjusted Resolution: {highest.EstimatedHours + 2} hours");
                Console.WriteLine($"Household Impact Score: {(manager.CalculateUrgencyScore(highest) * 5.62):N2}".Replace('.', ','));
                Console.ResetColor();
            }

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.ReadKey();
        }

        // Validation methods to prevent crashes 

        static int GetValidInt(string prompt, int min = 0, int max = int.MaxValue)
        {
            int val;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out val) && val >= min && val <= max)
                    return val;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: Please enter a whole number between {min} and {max}.");
                Console.ResetColor();
            }
        }

        static double GetValidDouble(string prompt)
        {
            double val;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out val))
                    return val;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Please enter a valid decimal number.");
                Console.ResetColor();
            }
        }
    }
}