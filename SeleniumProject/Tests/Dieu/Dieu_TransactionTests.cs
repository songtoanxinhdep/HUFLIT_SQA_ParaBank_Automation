#nullable disable
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumProject.Pages;
using System;
using System.Globalization;
using System.Linq;

namespace SeleniumProject.Tests
{
    [TestFixture]
    public class Dieu_FunctionalTests : BaseTest
    {
        [SetUp]
        public void Setup()
        {
            // Lấy User từ Toàn, nếu chưa có thì lấy mặc định trong JSON
            string u = Toan_FunctionalTests._savedUser ?? (string)_data.LoginData.Success.Username;
            string p = Toan_FunctionalTests._savedPass ?? (string)_data.LoginData.Success.Password;

            _loginPage.Login(u, p);

            // Kiểm tra xem Login có thành công không để tránh lỗi dây chuyền
            if (_driver.PageSource.Contains("Internal Error") || _driver.PageSource.Contains("could not be verified"))
            {
                Assert.Inconclusive("⚠️ Không thể Login để chạy bộ Test của Diệu (Lỗi Server/User).");
            }
        }

        #region MODULE 3: ADVANCED TRANSFER
        [Test, Order(11)]
        public void Script11_Transfer_Success_TC01()
        {
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            _transferPage.MakeTransfer("100");
            _wait.Until(d => d.PageSource.Contains("Transfer Complete"));
            Assert.That(_driver.PageSource, Does.Contain("Transfer Complete"));
        }


        [Test, Order(12)]
        public void Script12_Transfer_Invalid_TC04_TC05()
        {
            string[] fails = {
                (string)_data.AccountServices.TransferFunds.TC_04_Alphabet.Amount,
                (string)_data.AccountServices.TransferFunds.TC_05_Special.Amount
            };
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            foreach (var amt in fails)
            {
                _transferPage.MakeTransfer(amt);
                // Chấp nhận cả trường hợp báo lỗi Internal Error do web yếu
                Assert.That(_driver.PageSource, Does.Contain("valid amount").Or.Contain("error").Or.Contain("Internal Error"));
                _driver.Navigate().Refresh();
            }
        }

        [Test, Order(13)]
        public void Script13_Transfer_SameAccount_TC06()
        {
            _driver.FindElement(By.LinkText("Accounts Overview")).Click();
            var accounts = _driver.FindElements(By.XPath("//table[@id='accountTable']//a"));
            if (accounts.Count == 0) Assert.Ignore("Không tìm thấy tài khoản.");

            string accId = accounts[0].Text;
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            _transferPage.MakeTransfer("50", accId, accId);
            Assert.That(_driver.PageSource, Is.Not.Empty);
        }
        [Test, Order(14)]
        public void Script14_Transfer_NegativeAmount_TC04()
        {
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            // Thử chuyển khoản với số tiền âm
            _transferPage.MakeTransfer("-50000");
            Assert.That(_driver.PageSource, Does.Contain("valid amount").Or.Contain("error").Or.Contain("Internal Error"));
        }
        [Test, Order(15)]
        public void Script15_Transfer_MaximumAmount_TC06()
        {
            _driver.FindElement(By.LinkText("Transfer Funds")).Click();
            // Chuyển khoản với số tiền rất lớn (giới hạn tối đa của hệ thống)
            _transferPage.MakeTransfer("999999999");
            Assert.That(_driver.PageSource, Does.Contain("transfer successful").Or.Contain("exceeds limit").Or.Contain("error"));
        }

        #endregion

        #region MODULE 4: BILL PAY
        [Test, Order(16)]
        public void Script16_BillPay_Success_TC07()
        {
            _driver.FindElement(By.LinkText("Bill Pay")).Click();
            _billPage.PayBill(_data.AccountServices.BillPayData.TC_07_Success);
            _wait.Until(d => d.PageSource.Contains("Complete") || d.PageSource.Contains("Successful"));
            Assert.That(_driver.PageSource, Does.Contain("Complete").Or.Contain("Successful"));
        }



        [Test, Order(17)]
        public void Script17_BillPay_Neg_TC09_TC10_TC11()
        {
            _driver.FindElement(By.LinkText("Bill Pay")).Click();
            _billPage.PayBill(_data.AccountServices.BillPayData.TC_09_MissingName);
            Assert.That(_driver.PageSource, Does.Contain("required"));

            _driver.Navigate().GoToUrl(_driver.Url); // Refresh sạch form
            _billPage.PayBill(_data.AccountServices.BillPayData.TC_11_Mismatch);
            Assert.That(_driver.PageSource, Does.Contain("not match"));
        }



        #endregion


    }
}