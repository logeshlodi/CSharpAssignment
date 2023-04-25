using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace eCommerceTDD_Approach
{
    public class Report
    {
        private static ExtentReports extent;
        private static ExtentTest test;

        // Initialize the extent report
        public static void InitializeReport()
        {
            // Define the extent report configuration
            var htmlReporter = new ExtentJsonFormatter("path_to_report_file.html");
            extent = new ExtentReports();
            extent.AttachReporter(htmlReporter);
        }

        // Create a new test in the report
        public static void CreateTest(string testName)
        {
            test = extent.CreateTest(testName);
        }

        // Log a test step in the report
        public static void Log(Status status, string stepName, string details)
        {
            test.Log(status, stepName);
        }

        // Add a screenshot to the report
        public static void AddScreenshot(string screenshotPath)
        {
            test.AddScreenCaptureFromPath(screenshotPath);
        }

        // Flush and close the extent report
        public static void FlushReport()
        {
            extent.Flush();
        }
    }
}
