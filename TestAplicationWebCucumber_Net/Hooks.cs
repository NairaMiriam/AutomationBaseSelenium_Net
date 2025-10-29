using AventStack.ExtentReports.Gherkin.Model;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Reqnroll.BoDi;
using TestAplicationWebCucumber_Net.Drivers;
using WebDriverManager.DriverConfigs.Impl;

namespace TestAplicationWebCucumber_Net
{
    [Binding]
    public sealed class Hooks : DriverFactory

    {
        IWebDriver driver;
        private static ObjectContainer _container;

        public Hooks(ObjectContainer container)
        {
            _container = container;
        }


        [BeforeScenario("@tag1")]
        public void BeforeScenarioWithTag()
        {


        }
        [BeforeFeature]
        public static void beforeFeature(FeatureContext featureContext)
        {
            feature = _extent.CreateTest<Feature>(featureContext.FeatureInfo.Title);
        }


        [BeforeScenario(Order = 1)]
        public void FirstBeforeScenario()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5000);
           
            DriverFactory.driver = driver;
            _container.RegisterInstanceAs<IWebDriver>(driver);
        }

        [BeforeScenario]
        public void beforeScenario(ScenarioContext scenarioContext) 
        {
            scenario = feature.CreateNode<Scenario>(scenarioContext.ScenarioInfo.Title);
        }

        [AfterStep]
        public void afterStep(ScenarioContext scenarioContext)
        {
            var stepType = scenarioContext.StepContext.StepInfo.StepDefinitionType;
            var stepName = scenarioContext.StepContext.StepInfo.Text;
            var stepStatus = scenarioContext.StepContext.TestError;

            if (stepStatus == null)
            {
                switch (stepType.ToString())
                {
                    case "Given":
                        scenario.CreateNode<Given>(stepName).Pass("pass"); break;
                    case "When":
                        scenario.CreateNode<When>(stepName).Pass("pass"); break;
                    case "Then":
                        scenario.CreateNode<Then>(stepName).Pass("pass"); break;
                    case "And":
                        scenario.CreateNode<And>(stepName).Pass("pass"); break;
                }
            }
            else
            {
                switch (stepType.ToString())
                {
                    case "Given":
                        scenario.CreateNode<Given>(stepName).Fail(stepStatus.Message); break;
                    case "When":
                        scenario.CreateNode<When>(stepName).Fail(stepStatus.Message); break;
                    case "Then":
                        scenario.CreateNode<Then>(stepName).Fail(stepStatus.Message); break;
                    case "And":
                        scenario.CreateNode<And>(stepName).Fail(stepStatus.Message); break;
                }
            }
        }

        [BeforeTestRun]
        public void beforeTestRun()
        {
            reporter();
        }

        [AfterScenario]
        public void afterTestRun()
        {
           extentReportTeardDown();
        }

        [AfterScenario]
        public void AfterScenario()
        {
            var driver = _container.Resolve<IWebDriver>();
            if (driver != null)
            {
                driver.Close();
                driver.Quit();
            }
        }
    }
}