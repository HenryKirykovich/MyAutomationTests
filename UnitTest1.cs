using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace MyAutomationTests
{
    [TestFixture]
    public class SmartHandyTests
    {
        IWebDriver driver;
        WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        [Test]
        public void VisitSite_ClickQuote_ScrollPage()
        {
            // 1. Открыть сайт
            driver.Navigate().GoToUrl("https://smarthandyrepairs.com/");

            // 2. Ждём кнопку "Get a Free Quote" и кликаем по ней
            var quoteButton = wait.Until(d => d.FindElement(By.CssSelector("a[href='#contacts']")));
            quoteButton.Click();

            // 3. Ждём, пока секция контактов (#contacts) станет видимой
            var contactSection = wait.Until(d => d.FindElement(By.Id("contacts")));
            Assert.IsTrue(contactSection.Displayed, "Contacts section should be visible after clicking 'Get a Free Quote'");

            // 4. Прокрутка вниз (500px)
            Actions actions = new Actions(driver);
            actions.MoveByOffset(0, 500).Perform();
            System.Threading.Thread.Sleep(1000);

            // 5. Прокрутка вверх (300px)
            actions.MoveByOffset(0, -300).Perform();
            System.Threading.Thread.Sleep(1000);
        }

        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
