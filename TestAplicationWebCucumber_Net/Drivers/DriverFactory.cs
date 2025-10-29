using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace TestAplicationWebCucumber_Net.Drivers
{
    public class DriverFactory
    {
        public static IWebDriver driver;
        public static ExtentReports _extent;
        public static ExtentSparkReporter spark;
        public static ExtentTest feature;
        public static ExtentTest scenario;

        public static String dir = AppDomain.CurrentDomain.BaseDirectory;
        public static String testResultPath = dir.Replace("bin\\Debug\\net6.0", "TestResults");

        public void reporter()
        {
            _extent = new ExtentReports();
            spark = new ExtentSparkReporter($"{testResultPath}testReport.html");
            _extent.AttachReporter( spark );
            _extent.AddSystemInfo("windows", "9");
            _extent.CreateTest("Sample Test", "Test automation using C# ");
        }

        public static void extentReportTeardDown()
        {
            _extent.Flush();
        }

        public static IWebDriver openDriver
        {
            get
            {
                if (driver == null)
                {
                    new DriverManager().SetUpDriver(new ChromeConfig());
                    driver = new ChromeDriver();
                    driver.Manage().Window.Maximize();
                }
                return driver;
            }
        }

        
    }
    
}
