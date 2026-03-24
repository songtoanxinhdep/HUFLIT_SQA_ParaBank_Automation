using OpenQA.Selenium;

namespace SeleniumProject.Pages
{
    // Sử dụng Primary Constructor của C# 12
    public class RegisterPage(IWebDriver driver)
    {
        // Khai báo đủ các trường để ParaBank không báo lỗi thiếu thông tin
        private readonly By txtFirstName = By.Id("customer.firstName");
        private readonly By txtLastName = By.Id("customer.lastName");
        private readonly By txtAddress = By.Id("customer.address.street");
        private readonly By txtCity = By.Id("customer.address.city");
        private readonly By txtState = By.Id("customer.address.state");
        private readonly By txtZipCode = By.Id("customer.address.zipCode");
        private readonly By txtPhone = By.Id("customer.phoneNumber");
        private readonly By txtSSN = By.Id("customer.ssn");
        private readonly By txtUsername = By.Id("customer.username");
        private readonly By txtPassword = By.Id("customer.password");
        private readonly By txtConfirm = By.Id("repeatedPassword");
        private readonly By btnRegister = By.XPath("//input[@value='Register']");

        // ĐÂY LÀ HÀM CẬU ĐANG THIẾU/SAI TÊN
        public void FillBasicInfo(dynamic user)
        {
            // Tớ thêm lệnh Clear() để mỗi lần chạy Loop nó không bị dính chữ cũ
            void Send(By locator, string value)
            {
                var el = driver.FindElement(locator);
                el.Clear();
                el.SendKeys(value ?? "");
            }

            Send(txtFirstName, (string)user.FirstName);
            Send(txtLastName, (string)user.LastName);
            Send(txtAddress, (string)user.Address);
            Send(txtCity, (string)user.City);
            Send(txtState, (string)user.State);
            Send(txtZipCode, (string)user.ZipCode);
            Send(txtPhone, (string)user.Phone);
            Send(txtSSN, (string)user.SSN);
            Send(txtUsername, (string)user.Username);
            Send(txtPassword, (string)user.Password);
            Send(txtConfirm, (string)user.Confirm);
        }

        public void ClickRegister() => driver.FindElement(btnRegister).Click();
    }
}