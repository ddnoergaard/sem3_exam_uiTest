using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace selenium
{
    public class ZPotOnUITest: IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private const string Url = "file:///C:/Users/Silas/OneDrive/Skrivebord/Projects/Frontend%20(JavaScript)/Project-sem-3-frontend-main/Project-sem-3-frontend-main/index.html";

        public ZPotOnUITest()
        {
            _driver = new ChromeDriver();
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        }

        [Fact]
        public void CheckParkingSpotMockDataTest()
        {
            // Arrange
            _driver.Navigate().GoToUrl(Url);

            // Act
            IWebElement container = _wait.Until(d => d.FindElement(By.Id("table-container")));
            var rows = _wait.Until(d =>
            {
                var r = container.FindElements(By.CssSelector("tbody tr"));
                return r.Count > 0 ? r : null;
            });

            // Assert
            Assert.Equal(3, rows.Count);
        }

        [Fact]
        public void ClickStatistikSideTest()
        {
            // Arrange
            _driver.Navigate().GoToUrl(Url);

            // Act
            IWebElement link = _wait.Until(d => d.FindElement(By.Id("nav-statistic")));
            link.Click();
            _wait.Until(d => d.Url.Contains("statistic.html"));

            // Assert
            Assert.Contains("statistic.html", _driver.Url);
        }

        [Fact]
        public void CheckCarMockDataTest()
        {
            // Arrange
            _driver.Navigate().GoToUrl(Url);

            // Act
            IWebElement link = _wait.Until(d => d.FindElement(By.Id("nav-statistic")));
            link.Click();
            _wait.Until(d => d.Url.Contains("statistic.html"));

            IWebElement container = _wait.Until(d => d.FindElement(By.Id("table-statistic-container")));
            var rows = _wait.Until(d =>
            {
                var r = container.FindElements(By.CssSelector("tbody tr"));
                return r.Count > 0 ? r : null;
            });

            // Assert
            Assert.Contains("statistic.html", _driver.Url);
            Assert.Equal(5, rows.Count);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
