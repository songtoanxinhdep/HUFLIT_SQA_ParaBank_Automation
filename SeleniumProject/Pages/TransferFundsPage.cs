using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumProject.Pages
{
    public class TransferFundsPage(IWebDriver driver)
    {
        private readonly By txtAmount = By.Id("amount");
        private readonly By btnTransfer = By.XPath("//input[@value='Transfer']");
        private readonly By ddlFromAccount = By.Id("fromAccountId");
        private readonly By ddlToAccount = By.Id("toAccountId");
        private readonly By lblMessage = By.XPath("//div[@id='showResult']/h1");

        public void MakeTransfer(string amount, string fromAcc = null, string toAcc = null)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));

            // 1. Đợi Dropdown hiện hình
            wait.Until(d => d.FindElement(ddlFromAccount).Displayed);

            // 2. Nhập tiền
            var amountEl = driver.FindElement(txtAmount);
            amountEl.Clear();
            amountEl.SendKeys(amount ?? "");

            // 3. Chọn tài khoản NGUỒN (Dùng SelectByText vì Diệu bốc .Text từ link)
            if (!string.IsNullOrEmpty(fromAcc))
            {
                var fromSelect = new SelectElement(driver.FindElement(ddlFromAccount));
                fromSelect.SelectByText(fromAcc);
            }

            // --- MẸO NHỎ: Đợi 1 giây để AJAX của ParaBank kịp load lại Dropdown thứ 2 ---
            System.Threading.Thread.Sleep(1000);

            // 4. Chọn tài khoản ĐÍCH (Dùng SelectByText)
            if (!string.IsNullOrEmpty(toAcc))
            {
                var toSelect = new SelectElement(wait.Until(d => d.FindElement(ddlToAccount)));
                toSelect.SelectByText(toAcc);
            }

            // 5. Đợi nút Transfer sẵn sàng rồi mới bấm
            wait.Until(d => d.FindElement(btnTransfer).Enabled);
            driver.FindElement(btnTransfer).Click();
        }
    }
}