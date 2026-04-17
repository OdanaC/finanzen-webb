using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;

namespace FinanZen.Tests.Selenium
{
    public class RegisterTests
    {
        private IWebDriver _driver;
        private readonly string _baseUrl = "http://localhost:5289";

        [SetUp]
        public void ConfiguracionInicial()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            _driver = new ChromeDriver(options);
        }

        [Test]
        public void Registro_Exitoso_DebeRedirigirAUsuarios()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Auth/Register");

            string correoUnico = $"ana{DateTime.Now.Ticks}@test.com";

            _driver.FindElement(By.Name("Name")).SendKeys("Ana Perez");
            _driver.FindElement(By.Name("Email")).SendKeys(correoUnico);
            _driver.FindElement(By.Name("Password")).SendKeys("123456");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.Multiple(() =>
            {
                Assert.That(_driver.Url, Does.Contain("/Auth/Users"));
                Assert.That(_driver.PageSource, Does.Contain("Ana Perez"));
            });
        }

        [Test]
        public void Registro_ConCorreoVacio_DebeMostrarError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Auth/Register");

            _driver.FindElement(By.Name("Name")).SendKeys("Ana Perez");
            _driver.FindElement(By.Name("Password")).SendKeys("123456");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.Multiple(() =>
            {
                Assert.That(_driver.Url, Does.Contain("/Auth/Register"));
                Assert.That(_driver.PageSource, Does.Contain("correo"));
            });
        }

        [Test]
        public void Registro_ConContrasenaCorta_DebeMostrarError()
        {
            _driver.Navigate().GoToUrl($"{_baseUrl}/Auth/Register");

            string correoUnico = $"ana{DateTime.Now.Ticks}@test.com";

            _driver.FindElement(By.Name("Name")).SendKeys("Ana Perez");
            _driver.FindElement(By.Name("Email")).SendKeys(correoUnico);
            _driver.FindElement(By.Name("Password")).SendKeys("123");

            _driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            Assert.Multiple(() =>
            {
                Assert.That(_driver.Url, Does.Contain("/Auth/Register"));
                Assert.That(_driver.PageSource, Does.Contain("contraseña").IgnoreCase);
            });
        }

        [TearDown]
        public void LimpiezaFinal()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
