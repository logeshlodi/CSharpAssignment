using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace eCommerceTDD_Approach
{
    [TestFixture]
    public class Reports
    {
        private ExtentReports _extent;
        private ExtentTest _test;

        [OneTimeSetUp]
        public void SetupReporting()
        {
            var htmlReporter = new ExtentHtmlReporter(@"C:\Reports\MyReport.html");
            _extent = new ExtentReports();
            _extent.AttachReporter(htmlReporter);
        }

        [SetUp]
        public void SetupTest()
        {
            _test = _extent.CreateTest(TestContext.CurrentContext.Test.Name);
        }

        [TearDown]
        public void AfterTest()
        {
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stacktrace = TestContext.CurrentContext.Result.StackTrace;
            var errorMessage = TestContext.CurrentContext.Result.Message;

            Status logstatus;

            switch (status)
            {
                case NUnit.Framework.Interfaces.TestStatus.Failed:
                    logstatus = Status.Fail;
                    _test.Log(logstatus, "Test ended with " + logstatus + " – " + errorMessage);
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Inconclusive:
                    logstatus = Status.Warning;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
                case NUnit.Framework.Interfaces.TestStatus.Skipped:
                    logstatus = Status.Skip;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
                default:
                    logstatus = Status.Pass;
                    _test.Log(logstatus, "Test ended with " + logstatus);
                    break;
            }

            _extent.Flush();
        }
    }
}
