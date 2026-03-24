using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumProject.Pages;
using SeleniumProject.Utilities;
using System;

namespace SeleniumProject.Tests
{
    public class BaseTest
    {
        protected IWebDriver _driver;
        protected static dynamic _data; // Để static để dùng chung cho tất cả các class kế thừa
        protected WebDriverWait _wait;

        // Khai báo sẵn các Page
        protected LoginPage _loginPage;
        protected RegisterPage _registerPage;
        protected BillPayPage _billPage;
        protected AccountsOverviewPage _accountsPage;
        protected TransferFundsPage _transferPage;
        protected FindTransactionsPage _findPage;

        [OneTimeSetUp]
        public void BeforeAll()
        {
            // Chỉ đọc file JSON 1 lần duy nhất cho toàn bộ đợt chạy 20 Script
            _data = JsonReader.GetTestData();
        }

        [SetUp]
        public virtual void CommonSetup() // Thêm virtual để lớp con có thể override nếu cần
        {
            // 1. Khởi tạo hạ tầng
            _driver = new DriverFactory().InitDriver();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));

            _driver.Navigate().GoToUrl((string)_data.GUIData.HomepageURL);

            // 2. Khởi tạo tất cả các Page
            _loginPage = new LoginPage(_driver);
            _registerPage = new RegisterPage(_driver);
            _billPage = new BillPayPage(_driver);
            _accountsPage = new AccountsOverviewPage(_driver);
            _transferPage = new TransferFundsPage(_driver);
            _findPage = new FindTransactionsPage(_driver);
        }

        [TearDown]
        public virtual void CommonTearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}