
namespace MiniTestLibrary
{
    public class TestCaseResult
    {
        public TestCaseResult
            (string className, 
            string methodName,
            bool passed, 
            string? errorMessage)
        {
            this.ClassName = className;
            this.MethodName = methodName;
            this.Passed = passed;
            this.ErrorMessage = errorMessage;
        }

        public string ClassName { get; set; } = null!;
        public string MethodName { get; set; } = null!;
        public bool Passed { get; set; }
        public string? ErrorMessage { get; set; }
    }
}