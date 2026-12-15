using System.Diagnostics;
using Allure.Net.Commons;

namespace API_BDD_Acceptance_Test.Hooks
{
    using Reqnroll;
    
    [Binding]
    public class Hooks
    {
        private static readonly string ProjectRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../"));
        private static readonly string ResultPath = Path.Combine(ProjectRoot, "Reports", "allure-results");
        private static readonly string ReportPath = Path.Combine(ProjectRoot, "Reports", "allure-report");
       

        [BeforeTestRun]
        public static void CleanAllureResult()
        {
            AllureLifecycle.Instance.CleanupResultDirectory();
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            var process = new Process();
            process.StartInfo.FileName = "allure";
            process.StartInfo.Arguments = $"generate \"{ResultPath}\" --clean --single-file -o \"{ReportPath}\"";
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.UseShellExecute = false;

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new Exception($"Allure Report is not generated {error}");
            }
            
            var indexFile = Path.Combine(ReportPath, "index.html");
            Process.Start(new ProcessStartInfo
            {
                FileName   = "open",
                Arguments = $"\"{indexFile}\"",
                UseShellExecute = false,
            });
        }
    }
}