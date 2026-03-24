using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace SeleniumProject.Utilities
{
    public class DriverFactory : IDisposable
    {
        private IWebDriver? _driver;
        private bool _disposed = false;

        public IWebDriver InitDriver()
        {
            if (_driver != null) CloseDriver();

            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            // Ẩn thanh "Chrome is being controlled by automated test software"
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalChromeOption("useAutomationExtension", false);

            options.AddArgument("--disable-notifications");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);

            return _driver;
        }

        public void CloseDriver()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing) CloseDriver();
                _disposed = true;
            }
        }
    }
}