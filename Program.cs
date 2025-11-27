using System;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace CloudQATest{
    class Program{
        static void Main(string[] args){
            Console.WriteLine("Initializing Browser...");
            
            IWebDriver driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            try{
                string url = "https://app.cloudqa.io/home/AutomationPracticeForm";
                driver.Navigate().GoToUrl(url);


                WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
                Console.WriteLine("Navigated to form. Filling fields...");

                // First Name
                var firstName = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//label[contains(text(), 'First Name')]/following::input[1]")
                ));
                firstName.SendKeys("Aditya");

                // Last Name
                var lastName = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//label[contains(text(), 'Last Name')]/following::input[1]")
                ));
                lastName.SendKeys("Singh");

                // Mobile
                var mobile = wait.Until(ExpectedConditions.ElementIsVisible(
                    By.XPath("//label[contains(text(), 'Mobile')]/following::input[1]")
                ));
                mobile.SendKeys("7415968228");

            }
            catch (Exception ex){
                Console.WriteLine("ERROR: " + ex.Message);
            }
            finally{
                Console.WriteLine("Test Complete. Closing in 5 seconds...");
                Thread.Sleep(5000); 
                driver.Quit();
            }
        }
    }
}