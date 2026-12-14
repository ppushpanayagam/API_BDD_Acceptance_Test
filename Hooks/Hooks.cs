
using System.Diagnostics;
using Allure.Net.Commons;

namespace API_BDD_Acceptance_Test.Hooks
{
    using Reqnroll;
    
    [Binding]
    public class Hooks
    {
       

        [BeforeScenario]
        public void CleanAllureResult()
        {
            AllureLifecycle.Instance.CleanupResultDirectory();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            var process = new Process();
            process.StartInfo.FileName = "allure";
            process.StartInfo.Arguments = "generate Reports/allure-results --clean -o Reports/allure-report";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;

            process.Start();
            process.WaitForExit();
        }
    }
}