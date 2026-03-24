using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Globalization;

namespace SeleniumProject.Pages
{
    public class AccountsOverviewPage(IWebDriver driver)
    {
        private readonly By tblAccount = By.Id("accountTable");
        private readonly By rowAccount = By.XPath("//table[@id='accountTable']/tbody/tr");

        public double GetBalance(int index)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));

            // ĐỢI cho đến khi danh sách hàng (rows) có ít nhất (index + 1) phần tử
            var rows = wait.Until(d => {
                var r = d.FindElements(By.XPath("//table[@id='accountTable']/tbody/tr[@class='ng-scope']"));
                return (r.Count > index) ? r : null;
            });

            // Lấy cột Balance (Cột số 2)
            string text = rows[index].FindElements(By.TagName("td"))[1].Text;

            // Làm sạch chuỗi tiền (bỏ $, dấu phẩy, v.v.)
            string cleanAmount = new string(text.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());

            return double.Parse(cleanAmount, CultureInfo.InvariantCulture);
        }
    }
}