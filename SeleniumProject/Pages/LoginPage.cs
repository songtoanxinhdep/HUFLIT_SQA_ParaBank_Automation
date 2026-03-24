using OpenQA.Selenium;
using System;

namespace SeleniumProject.Pages
{
    public class LoginPage(IWebDriver driver)
    {
        // Locators
        private readonly By txtUsername = By.Name("username");
        private readonly By txtPassword = By.Name("password");
        private readonly By btnLogin = By.XPath("//input[@value='Log In']");
        private readonly By lnkLogout = By.LinkText("Log Out");

        // Bổ sung: Locator cho thông báo lỗi khi login thất bại (Negative Cases)
        private readonly By lblErrorMessage = By.ClassName("error");

        /// <summary>
        /// Thực hiện login. Có thêm bước Clear để chạy Loop không bị dính chữ.
        /// </summary>
        public void Login(string user, string pass)
        {
            // Clear trước khi điền để tránh "john_01john_02" khi chạy nhiều case
            var userField = driver.FindElement(txtUsername);
            userField.Clear();
            userField.SendKeys(user ?? "");

            var passField = driver.FindElement(txtPassword);
            passField.Clear();
            passField.SendKeys(pass ?? "");

            driver.FindElement(btnLogin).Click();
        }

        public void ClickLogout()
        {
            try
            {
                driver.FindElement(lnkLogout).Click();
            }
            catch (NoSuchElementException)
            {
                // Nếu không thấy nút Logout (do login fail), bỏ qua để không văng lỗi test
                Console.WriteLine("Nút Logout không xuất hiện - Có thể do chưa Login.");
            }
        }

        // Dùng cho TC_33 (GUI Test)
        public bool IsLoginButtonEnabled() => driver.FindElement(btnLogin).Enabled;

        // Bổ sung: Lấy thông báo lỗi để Assert cho các case TC_08 -> TC_12
        public string GetErrorMessage()
        {
            try
            {
                return driver.FindElement(lblErrorMessage).Text;
            }
            catch
            {
                return "";
            }
        }
    }
}