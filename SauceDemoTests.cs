using System;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace TMA.UiTest.Simple
{
    // A small set of UI tests for https://www.saucedemo.com
    // Stack: NUnit + Selenium WebDriver. One browser is started before each test
    // and closed after it. Selenium Manager downloads the Chrome driver automatically.
    [TestFixture]
    public class SauceDemoTests
    {
        private IWebDriver _driver;

        [SetUp]
        public void SetUp()
        {
            _driver = new ChromeDriver();
            _driver.Manage().Window.Maximize();
            // A small wait so elements have time to appear before we look for them.
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
            _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        }

        [TearDown]
        public void TearDown()
        {
            _driver.Quit();
        }

        // Helper: fill in the login form and submit.
        private void LogIn(string username, string password)
        {
            _driver.FindElement(By.Id("user-name")).SendKeys(username);
            _driver.FindElement(By.Id("password")).SendKeys(password);
            _driver.FindElement(By.Id("login-button")).Click();
        }

        // PASSES: an example of a working test, for reference.
        [Test]
        public void ValidUser_CanLogIn()
        {
            LogIn("standard_user", "secret_sauce");

            var heading = _driver.FindElement(By.ClassName("title")).Text;
            Assert.That(heading, Is.EqualTo("Products"));
        }

        // FAILS: this test has one bug. Run it, read the failure, and fix it.
        [Test]
        public void LockedOutUser_SeesAnError()
        {
            LogIn("locked_out_user", "secret_sauce");

            var error = _driver.FindElement(By.CssSelector("[data-test='error']")).Text;
            Assert.That(error, Is.EqualTo("Epic sadface: Username and password do not match any user in this service"));
        }

        // TO DO: write this test.
        // Log in as standard_user, add the "Sauce Labs Backpack" to the cart,
        // then check that the cart badge shows "1".
        [Test]
        public void AddingBackpack_ShowsOneItemInCart()
        {
            LogIn("standard_user", "secret_sauce");

            Assert.Fail("Not implemented yet - complete this test.");
        }
    }
}
