using System;
// Elmey Nicolene Stapelberg
// Software Design & Testing with C# 
// SDT621 - Formative Assessment 1 
// Section B - Question 1
namespace EmfuleniServiceAppSectionBQ1
{
    public class UtilitiesManager
    {
        // Method to calculate Urgency Score: (Priority * Severity)
        public double CalculateUrgencyScore(ServiceRequest request)
        {
            return request.PriorityLevel * request.SeverityLevel;
        }

        // Generate a report with the requested color scheme
        public void GenerateServiceReport(ServiceRequest request)
        {
            double urgency = CalculateUrgencyScore(request);

            // Header in Purple
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n==== Service Report ====");

            // Text in Pinkish-Purple
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Resident: {request.Resident.Name}");
            Console.WriteLine($"Service Type: {request.RequestType}");
            Console.WriteLine($"Urgency Score: {urgency}");

            // Display the  hours and household impact
            Console.WriteLine($"Adjusted Resolution: {request.EstimatedHours + 4} hours");
            Console.WriteLine($"Household Impact Score: {urgency * 5.62:N2}".Replace('.', ','));
            Console.ResetColor();
        }
    }
}