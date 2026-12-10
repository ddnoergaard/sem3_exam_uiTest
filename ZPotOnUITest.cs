using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace selenium
{
    public class ZPotOnUITest: IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private const string Url = "https://zpoton.danieldn.dk/";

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
            IWebElement link = _wait.Until(d => d.FindElement(By.LinkText("Statistik")));
            link.Click();
            _wait.Until(d => d.Url.Contains("stats.html"));

            // Assert
            Assert.Equal("https://zpoton.danieldn.dk/stats.html", _driver.Url);
        }

        [Fact]
        public void CheckCarMockDataTest()
        {
            // Arrange
            _driver.Navigate().GoToUrl(Url);

            // Act
            IWebElement link = _wait.Until(d => d.FindElement(By.LinkText("Statistik")));
            link.Click();
            _wait.Until(d => d.Url.Contains("stats.html"));

            IWebElement container = _wait.Until(d => d.FindElement(By.Id("stats-table")));
            var rows = _wait.Until(d =>
            {
                var r = container.FindElements(By.CssSelector("tbody tr"));
                return r.Count > 1 ? r : null; // venter til bilerne er hentet
            });

            // Assert
            Assert.Equal("https://zpoton.danieldn.dk/stats.html", _driver.Url);
            Assert.Equal(7, rows.Count);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
