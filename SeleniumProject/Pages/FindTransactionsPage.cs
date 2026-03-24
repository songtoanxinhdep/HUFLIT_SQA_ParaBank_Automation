#nullable disable
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumProject.Pages
{
    public class FindTransactionsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        // Dùng Constructor truyền thống để máy nào, C# bản nào cũng chạy được
        public FindTransactionsPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        }

        // 1. Locators (Dùng XPath để né hoàn toàn lỗi dấu chấm trong ID của CSS)
        private readonly By txtTransactionId = By.XPath("//*[@id='criteria.transactionId']");
        private readonly By txtDate = By.XPath("//*[@id='criteria.onDate']");
        private readonly By txtFromDate = By.XPath("//*[@id='criteria.fromDate']");
        private readonly By txtToDate = By.XPath("//*[@id='criteria.toDate']");
        private readonly By txtAmount = By.XPath("//*[@id='criteria.amount']");

        // Giữ nguyên các nút bấm (XPath của cậu viết rất chuẩn rồi)
        private readonly By btnFindById = By.XPath("//button[@ng-click=\"criteria.searchType = 'ID'\"]");
        private readonly By btnFindByDate = By.XPath("//button[@ng-click=\"criteria.searchType = 'DATE'\"]");
        private readonly By btnFindByDateRange = By.XPath("//button[@ng-click=\"criteria.searchType = 'DATE_RANGE'\"]");
        private readonly By btnFindByAmount = By.XPath("//button[@ng-click=\"criteria.searchType = 'AMOUNT'\"]");

        private readonly By tblResult = By.Id("transactionTable");

        // Hàm Helper: Đợi phần tử có thể TƯƠNG TÁC được rồi mới nhập
        private void Send(By loc, string val)
        {
            var el = _wait.Until(ExpectedConditions.ElementToBeClickable(loc));
            el.Clear();
            el.SendKeys(val ?? "");
        }

        // Helper cho việc Click: Đợi nút bấm sẵn sàng
        private void ClickButton(By loc)
        {
            var btn = _wait.Until(ExpectedConditions.ElementToBeClickable(loc));
            btn.Click();
        }

        public void FindById(string id)
        {
            Send(txtTransactionId, id);
            ClickButton(btnFindById);
        }

        public void FindByDate(string date)
        {
            Send(txtDate, date);
            ClickButton(btnFindByDate);
        }

        public void FindByDateRange(string from, string to)
        {
            Send(txtFromDate, from);
            Send(txtToDate, to);
            ClickButton(btnFindByDateRange);
        }

        public void FindByAmount(string amount)
        {
            Send(txtAmount, amount);
            ClickButton(btnFindByAmount);
        }

        public bool IsResultTableDisplayed()
        {
            try
            {
                return _wait.Until(d => d.FindElement(tblResult).Displayed);
            }
            catch
            {
                return false;
            }
        }
    }
}