
namespace MiniTestLibrary
{
    public class TestResult
    {
        public TestResult()
        {
            this.DiscoveredTests = 0;
            this.PassedTests = 0;
            this.FailedTests = 0;
        }

        public int DiscoveredTests { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
    }
}