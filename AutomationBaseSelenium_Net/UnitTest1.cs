using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AutomationBaseSelenium_Net
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void googleTest()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.google.com/");
            IWebElement txtSearch = driver.FindElement(By.Name("q"));
            txtSearch.SendKeys("SELENIUM");
            txtSearch.Submit();
            Assert.Pass();
            driver.Close();
        }

        [Test]        
        public void demoQATest()
        {
            IWebDriver driver = new ChromeDriver();
            driver.Navigate().GoToUrl("http://eaapp.somee.com/");

            IWebElement btnLogin = driver.FindElement(By.Id("loginLink"));
            btnLogin.Click();

            IWebElement txtUser = driver.FindElement(By.Id("UserName"));
            txtUser.SendKeys("nairaprueba@gmail.com");

            IWebElement txtPassword = driver.FindElement(By.Id("Password"));
            txtPassword.SendKeys("contraseña123");

            IWebElement btnIngresar = driver.FindElement(By.Id("loginIn"));
            btnIngresar.Click();

            IWebElement getMessage = driver.FindElement(By.ClassName("validation-summary-errors"));
            Console.WriteLine("----MENSAJE DE VALIDACION: " + getMessage.Text);
            if (getMessage.Text.Equals("Invalid login attempt."))
            {
                Console.WriteLine("!!!! PRUEBA CON EXITO !!!!");
                Assert.Pass();
            }
            else
            {
                Console.WriteLine("!!!! PRUEBA FALLIDA !!!!");
                Assert.Fail();
            }
                
            driver.Quit();
            driver.Close();

        }

    }
}