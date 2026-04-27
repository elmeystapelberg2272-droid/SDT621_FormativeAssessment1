// Elmey Nicolene Stapelberg
// Software Design & Testing with C# 
// SDT621 - Formative Assessment 1 
// Section B - Question 1
namespace EmfuleniServiceAppSectionBQ1
{
    // Class to store service the request details
    public class ServiceRequest
    {
        public Resident Resident { get; set; }
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; } // Range 1-5
        public int SeverityLevel { get; set; } // Range 1-10
        public double EstimatedHours { get; set; }
    }
}