namespace API_BDD_Acceptance_Test.Hooks
{
    using Reqnroll;
    
    [Binding]
    public class Hooks
    {

        [BeforeScenario]
        public void BeforeScenario()
        {
            Console.WriteLine("BeforeScenario");
        }

        [AfterScenario]
        public void AfterScenario()
        {
            Console.WriteLine("AfterScenario");
        }
    }
}