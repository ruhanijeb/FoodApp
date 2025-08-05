using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using FastBite.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;
using XunitOrderer;
using OpenQA.Selenium.Support.UI;
using System.IO;

namespace FastBite.Tests
{

    [TestCaseOrderer("FastBite.Tests.PriorityOrderer", "FastBite.Tests")]
    public class FastBiteCrudTests : IClassFixture<WebApplicationFactory<FastBite.Startup>>, IDisposable
    {

        private IWebDriver _driver;
        public ApplicationDbContext _db;

        public FastBiteCrudTests()
        {
            //    // _factory=factory;
            var opts = new ChromeOptions();
            opts.AddArgument("--headless");
            _driver = new ChromeDriver(opts);

        }

        [Fact, TestPriority(6)]
        public void addCategory()
        {

            _driver.Navigate()
             .GoToUrl("http://localhost:8000/Admin/Category");
            _driver.FindElement(By.XPath("//a[contains(text(),'Create New')]")).Click();
            _driver.FindElement(By.Id("Name"))
        .SendKeys("Apetizer");
            _driver.FindElement(By.XPath("//input[@value='Create']")).Click();

            string categoryName = _driver.FindElement(
            By.XPath("//table/tbody/tr[2]/td[1]")).Text;
            Assert.Equal("Apetizer", categoryName);
            _driver.FindElement(By.XPath("//a[contains(text(),'Create New')]")).Click();
            _driver.FindElement(By.Id("Name"))
        .SendKeys("Biryani");
            _driver.FindElement(By.XPath("//input[@value='Create']")).Click();
            string categoryName1 = _driver.FindElement(
           By.XPath("//table/tbody/tr[3]/td[1]")).Text;
            Assert.Equal("Biryani", categoryName1);
            IEnumerable<IWebElement> buttons = _driver.FindElements(By.XPath("//a[contains(text(),'Edit')]"));
            buttons.First().Click();
            _driver.FindElement(By.Id("Name")).Clear();
            _driver.FindElement(By.Id("Name"))
            .SendKeys("Apetizer1");
            _driver.FindElement(By.XPath("//input[@value='Update']")).Click();
            string categoryName3 = _driver.FindElement(
          By.XPath("//table/tbody/tr[2]/td[1]")).Text;
            Assert.Equal("Apetizer1", categoryName3);
        }
        [Fact, TestPriority(7)]
        public void addSubcategory()
        {

            _driver.Navigate()
             .GoToUrl("http://localhost:8000/Admin/SubCategory");
            _driver.FindElement(By.XPath("//a[contains(text(),'Create New')]")).Click();
            _driver.FindElement(By.Id("subCategory_Name"))
       .SendKeys("Beverages");
            _driver.FindElement(By.XPath("//input[@value='Create']")).Click();

            string subcategoryName = _driver.FindElement(
            By.XPath("//table/tbody/tr[2]/td[1]")).Text;
            Assert.Equal("Beverages", subcategoryName);
            string categoryName = _driver.FindElement(
            By.XPath("//table/tbody/tr[2]/td[2]")).Text;
            Assert.Equal("Apetizer1", categoryName);
            _driver.FindElement(By.XPath("//a[contains(text(),'Create New')]")).Click();
            _driver.FindElement(By.Id("subCategory_Name"))
       .SendKeys("Mocktails");
            _driver.FindElement(By.XPath("//input[@value='Create']")).Click();

            string subcategoryName2 = _driver.FindElement(
            By.XPath("//table/tbody/tr[3]/td[1]")).Text;
            Assert.Equal("Mocktails", subcategoryName2);
            string categoryName2 = _driver.FindElement(
            By.XPath("//table/tbody/tr[3]/td[2]")).Text;
            Assert.Equal("Apetizer1", categoryName2);
            _driver.FindElement(By.XPath("//a[contains(text(),'Create New')]")).Click();
            new SelectElement(_driver.FindElement(By.Id("ddCategoryList"))).SelectByText("Biryani");
            _driver.FindElement(By.Id("subCategory_Name"))
         .SendKeys("Veg");
            _driver.FindElement(By.XPath("//input[@value='Create']")).Click();

            string subcategoryName3 = _driver.FindElement(
            By.XPath("//table/tbody/tr[4]/td[1]")).Text;
            Assert.Equal("Veg", subcategoryName3);
            string categoryName3 = _driver.FindElement(
            By.XPath("//table/tbody/tr[4]/td[2]")).Text;
            Assert.Equal("Biryani", categoryName3);
            IEnumerable<IWebElement> buttons = _driver.FindElements(By.XPath("//a[contains(text(),'Edit')]"));
            buttons.First().Click();
            _driver.FindElement(By.Id("subCategory_Name")).Clear();
            _driver.FindElement(By.Id("subCategory_Name"))
            .SendKeys("Beverages1");

        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}