using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.IO;

namespace UnitPro_DataDrivent
{
    [TestClass]
    public class DataDriven
    {
        private IWebDriver _driver;
        [TestInitialize]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();  
        }
        [TestCleanup]
        public void DriverClean()
        {
            if(_driver !=null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
        [TestMethod]
        public void TC_DataDriven()
        {
            string[] lines = File.ReadAllLines(@"C:\My Directory\Automation Scripts\DataSets\Credentials_valied.txt");
            for(int i=1;i<lines.Length;i++)
            {
                string[] records = lines[i].Split(',');
                string _username = records[0];
                string _password = records[1];
                _driver.FindElement(By.Id("username")).Clear();
                _driver.FindElement(By.Id("username")).SendKeys(_username);
                _driver.FindElement(By.Id("password")).Clear();
                _driver.FindElement(By.Id("password")).SendKeys(_password);
                _driver.FindElement(By.Id("login")).Click();
                
            }
        }
    }
}
