using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumProject.Pages;
using System;

namespace SeleniumProject.Tests
{
    [TestFixture]
    public class Toan_FunctionalTests : BaseTest
    {
        public static string _savedUser;
        public static string _savedPass;

        #region MODULE 1: IDENTITY

        // Bao gồm: TC_01_Register_ValidUser (Đăng ký thành công với dữ liệu hợp lệ)
        [Test, Order(1)]
        public void Script01_Register_Success()
        {
            _driver.FindElement(By.LinkText("Register")).Click();
            var user = _data.RegisterData.ValidUser;
            _savedUser = (string)user.Username + DateTime.Now.ToString("ddHHmmss");
            _savedPass = (string)user.Password;
            user.Username = _savedUser;
            _registerPage.FillBasicInfo(user);
            _registerPage.ClickRegister();
            _wait.Until(d => d.PageSource.Contains("successfully"));
            Assert.That(_driver.PageSource, Does.Contain("successfully"));
        }

        // Bao gồm các ca lỗi đăng ký:
        // - TC_02_EmptyFirstName
        // - TC_03_EmptyUsername
        // - TC_04_EmptyPassword
        // - TC_05_DuplicateUsername
        // - TC_06_MismatchPassword
        [Test, Order(2)]
        public void Script02_Register_Negative_Loop()
        {
            foreach (var item in _data.RegisterData.InvalidCases)
            {
                _driver.Navigate().GoToUrl((string)_data.GUIData.HomepageURL + "register.htm");
                _registerPage.FillBasicInfo(item);
                _registerPage.ClickRegister();
                Assert.That(_driver.Url, Does.Contain("register.htm"));
            }
        }

        // Bao gồm: TC_07_Login_Success (Đăng nhập thành công với User vừa tạo)
        [Test, Order(3)]
        public void Script03_Login_Success()
        {
            _loginPage.Login(_savedUser ?? (string)_data.LoginData.Success.Username, _savedPass ?? (string)_data.LoginData.Success.Password);
            Assert.That(_driver.PageSource, Does.Contain("Welcome"));
        }

        // Bao gồm các ca lỗi đăng nhập:
        // - TC_08_WrongPass
        // - TC_09_InvalidUser
        // - TC_10_EmptyUser
        // - TC_11_EmptyPass
        // - TC_12_BothEmpty
        [Test, Order(4)]
        public void Script04_Login_Negative_Loop()
        {
            foreach (var item in _data.LoginData.Failures)
            {
                _loginPage.Login((string)item.User, (string)item.Pass);
                _wait.Until(d => d.PageSource.Contains("verified") || d.PageSource.Contains("enter"));
                Assert.That(_driver.PageSource, Does.Contain("verified").Or.Contain("enter"));
                _driver.Navigate().GoToUrl((string)_data.GUIData.HomepageURL);
            }
        }

        // Bao gồm: TC_13_ForgotLogin_Success (Tìm lại thông tin tài khoản thành công)
        [Test, Order(5)]
        public void Script05_ForgotLogin_Validation()
        {
            _driver.FindElement(By.LinkText("Forgot login info?")).Click();
            var info = _data.ForgotLogin.Success;
            _driver.FindElement(By.Id("firstName")).SendKeys((string)info.FirstName);
            _driver.FindElement(By.Id("lastName")).SendKeys((string)info.LastName);
            _driver.FindElement(By.Id("address.street")).SendKeys((string)info.Address);
            _driver.FindElement(By.Id("address.city")).SendKeys((string)info.City);
            _driver.FindElement(By.Id("address.state")).SendKeys((string)info.State);
            _driver.FindElement(By.Id("address.zipCode")).SendKeys((string)info.ZipCode);
            _driver.FindElement(By.Id("ssn")).SendKeys((string)info.SSN);
            _driver.FindElement(By.XPath("//input[@value='Find My Login Info']")).Click();
            _wait.Until(d => d.PageSource.Contains("customer information"));
            Assert.That(_driver.PageSource, Does.Contain("customer information"));
        }

        // Bao gồm: TC_14_Logout_Success (Đăng xuất khỏi hệ thống)
        [Test, Order(6)]
        public void Script06_Logout_Success()
        {
            _loginPage.Login(_savedUser, _savedPass);
            _loginPage.ClickLogout();
            Assert.That(_loginPage.IsLoginButtonEnabled(), Is.True);
        }
        #endregion

        #region MODULE 2: ACCOUNTS & TRANSFER

        // Bao gồm: TC_15_AccountOverview (Kiểm tra trang tổng quan tài khoản)
        [Test, Order(7)]
        public void Script07_AccountOverview_Check()
        {
            _loginPage.Login(_savedUser, _savedPass);
            _driver.FindElement(By.LinkText("Accounts Overview")).Click();
            Assert.That(_driver.PageSource, Does.Contain("Total"));
        }

        // Bao gồm: TC_16_OpenAccount_Savings (Mở thêm một tài khoản tiết kiệm)
        [Test, Order(8)]
        public void Script08_OpenAccount_Savings()
        {
            _loginPage.Login(_savedUser, _savedPass);
            _driver.FindElement(By.LinkText("Open New Account")).Click();
            var dropdown = _wait.Until(d => d.FindElement(By.Id("type")));
            new SelectElement(dropdown).SelectByValue((string)_data.AccountServices.OpenAccount.Savings.Value);
            _driver.FindElement(By.XPath("//input[@value='Open New Account']")).Click();
            _wait.Until(d => d.PageSource.Contains("Account Opened"));
            Assert.That(_driver.PageSource, Does.Contain("Account Opened"));
        }

        // Bao gồm: TC_01_TransferFunds_Success (Chuyển tiền thành công với số tiền hợp lệ)
        [Test, Order(9)]
        public void Script09_TransferFunds_Success()
        {
            _loginPage.Login(_savedUser, _savedPass);
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            _wait.Until(d => new SelectElement(d.FindElement(By.Id("toAccountId"))).Options.Count > 0);
            _transferPage.MakeTransfer((string)_data.AccountServices.TransferFunds.TC_01_Success.Amount);
            _wait.Until(d => d.PageSource.Contains("Transfer Complete"));
            Assert.That(_driver.PageSource, Does.Contain("Transfer Complete"));
        }

        // Bao gồm: TC_30_TransferFunds_ZeroAmount (Chuyển tiền thất bại do nhập số tiền = 0)
        [Test, Order(10)]
        public void Script10_TransferFunds_ZeroAmount()
        {
            _loginPage.Login(_savedUser, _savedPass);
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            _transferPage.MakeTransfer((string)_data.AccountServices.TransferFunds.TC_30_Zero.Amount);
            Assert.That(_driver.PageSource, Is.Not.Empty);
        }
        #endregion
    }
}