using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SeleniumProject.Pages
{
    public class BillPayPage(IWebDriver driver)
    {
        // Các locator giữ nguyên
        private readonly By txtName = By.Name("payee.name");
        private readonly By txtAddress = By.Name("payee.address.street");
        private readonly By txtCity = By.Name("payee.address.city");
        private readonly By txtState = By.Name("payee.address.state");
        private readonly By txtZip = By.Name("payee.address.zipCode");
        private readonly By txtPhone = By.Name("payee.phoneNumber");
        private readonly By txtAccount = By.Name("payee.accountNumber");
        private readonly By txtVerify = By.Name("verifyAccount");
        private readonly By txtAmount = By.Name("amount");
        private readonly By btnSend = By.XPath("//input[@value='Send Payment']");

        public void PayBill(dynamic data)
        {
            // 1. Đợi ô nhập liệu đầu tiên xuất hiện (Tránh lỗi trang chưa load xong)
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(txtName).Displayed);

            // 2. Hàm Helper thông minh: Nếu thiếu trường trong JSON thì mặc định là chuỗi rỗng ""
            void SafeSend(By loc, dynamic value)
            {
                try
                {
                    var el = driver.FindElement(loc);
                    el.Clear();
                    // Ép kiểu về string, nếu value null hoặc thuộc tính không tồn tại thì dùng ""
                    el.SendKeys(value?.ToString() ?? "");
                }
                catch
                {
                    // Nếu thuộc tính hoàn toàn không có trong JSON, bỏ qua không nhập để test lỗi "Trống"
                }
            }

            // 3. Thực hiện điền form
            SafeSend(txtName, data.Name);
            SafeSend(txtAddress, data.Address);
            SafeSend(txtCity, data.City);
            SafeSend(txtState, data.State);
            SafeSend(txtZip, data.ZipCode);
            SafeSend(txtPhone, data.Phone);
            SafeSend(txtAccount, data.Account);
            SafeSend(txtVerify, data.VerifyAccount);
            SafeSend(txtAmount, data.Amount);

            // 4. Bấm gửi
            driver.FindElement(btnSend).Click();
        }
    }
}