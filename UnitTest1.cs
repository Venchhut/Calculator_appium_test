using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace Calculator_appium_test
{
    public class Tests
    {
        private AndroidDriver driver;
        [SetUp]
        public void Setup()
        {
            var options = new AppiumOptions();
            options.PlatformName = "Android";
            options.DeviceName = "HUCE01";
            options.PlatformVersion = "13";


            options.AddAdditionalAppiumOption("appPackage", "com.transsion.calculator");
            options.AddAdditionalAppiumOption("appActivity", "com.transsion.calculator.Calculator");

            options.AutomationName = "UiAutomator2";

            driver = new AndroidDriver(
                new Uri("http://127.0.0.1:4723"), options);
        }

        [Test]
        public void Test1()
        {
            driver.FindElement(By.Id("com.transsion.calculator:id/digit_1")).Click();


            driver.FindElement(By.Id("com.transsion.calculator:id/op_add")).Click();


            driver.FindElement(By.Id("com.transsion.calculator:id/digit_1")).Click();


            var result = driver.FindElement(By.Id("com.transsion.calculator:id/result")).Text;
            Assert.That(result, Is.EqualTo("2"));

         
        }

        [TearDown]
        public void Teardown()
        {
            try
            {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during teardown: {ex.Message}");
            }
        }
    }
}