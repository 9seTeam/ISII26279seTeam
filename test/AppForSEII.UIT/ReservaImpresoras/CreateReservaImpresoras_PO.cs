using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservaImpresoras {
    public class CreateReservaImpresoras_PO : PageObject {

        private By _nombreBy = By.Id("NombreCliente");
        private By _validationBy = By.CssSelector("li.validation-message");
        private By _errorsShownBy = By.Id("ErrorsShown");
        private By _dialogOkBy = By.Id("Button_DialogOK");
        private By _totalPriceBy = By.XPath("//p[b[contains(.,'Precio total')]]");

        public CreateReservaImpresoras_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        // datos del cliente (el usuario sale de la sesión)
        public void FillInReservaInfo(string nombre, string apellidos, string direccionFacturacion,
            string metodoPago) {
            WaitForBeingVisible(_nombreBy);
            Fill(() => _driver.FindElement(By.Id("NombreCliente")), nombre);
            Fill(() => _driver.FindElement(By.Id("ApellidosCliente")), apellidos);
            Fill(() => _driver.FindElement(By.Id("DireccionFacturacion")), direccionFacturacion);

            //"Tarjeta de crédito", "PayPal" o "Bizum"
            new SelectElement(_driver.FindElement(By.Id("MetodoPago"))).SelectByText(metodoPago);
        }

        // cambia el tiempo de reserva de una impresora: "1 hora", "2 horas", ... "1 día", "2 días"
        public void SetTiempoReserva(string nombreImpresora, string tiempo) {
            var by = By.XPath($"//tr[@id='ImpresoraData_{nombreImpresora}']//select");
            WaitForBeingVisible(by);
            for (int i = 0; i < 5; i++) {
                try {
                    new SelectElement(_driver.FindElement(by)).SelectByText(tiempo);
                    break;
                }
                catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(300);
                }
            }
            //dejamos que Blazor termine de repintar el subtotal y el total
            System.Threading.Thread.Sleep(1000);
        }

        // subtotal de la fila de la impresora (octava columna), p. ej. "10,00 €"
        public string GetSubtotal(string nombreImpresora) =>
            _driver.FindElement(By.XPath($"//tr[@id='ImpresoraData_{nombreImpresora}']/td[8]")).Text.Trim();

        // "Precio total: 10,00 €" (el párrafo contiene también el botón Modificar, por eso se usa Contains)
        public bool CheckTotalPrice(string price) {
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(d =>
                    d.FindElement(_totalPriceBy).Text.Contains(price));
                return true;
            }
            catch (WebDriverTimeoutException) {
                _output.WriteLine("Precio total real: '" + _driver.FindElement(_totalPriceBy).Text + "'");
                return false;
            }
        }

        // Confirmar reserva (abre el diálogo de confirmación)
        public void PressConfirmarYPagar() {
            System.Threading.Thread.Sleep(500);
            ClickSafe(By.Id("Submit"));
        }

        public void ConfirmDialog() => ClickSafe(_dialogOkBy);

        public void CancelDialog() => ClickSafe(By.Id("Button_DialogCancel"));

        // volver a modificar las impresoras
        public void PressModifyImpresoras() => ClickSafe(By.Id("ModifyImpresoras"));

        public bool CheckListOfReservaItems(List<string[]> expectedItems) =>
            CheckBodyTable(expectedItems, By.Id("TableOfReservaItems"));

        public bool CheckSubmitDisabled() => !_driver.FindElement(By.Id("Submit")).Enabled;

        // errores de validación: li.validation-message (DataAnnotations) o #ErrorsShown (mensaje de la página).
        // Si no hay errores a la vista y el diálogo está abierto, se pulsa Save y se vuelve a esperar.
        public string ReturnValidationError() {
            if (!WaitForErrors(3)) {
                if (_driver.FindElements(_dialogOkBy).Count > 0) {
                    _output.WriteLine("No hay errores aún y el diálogo está abierto: se pulsa Save");
                    ConfirmDialog();
                }
                WaitForErrors(8);
            }

            var validation = _driver.FindElements(_validationBy).Where(e => e.Displayed).ToList();
            if (validation.Count > 0)
                return string.Join(" | ", validation.Select(e => e.Text));

            var errorsShown = _driver.FindElements(_errorsShownBy).Where(e => e.Displayed).ToList();
            if (errorsShown.Count > 0)
                return errorsShown[0].Text;

            _output.WriteLine("No se ha mostrado ningún error de validación");
            return "";
        }

        private bool WaitForErrors(int seconds) {
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(seconds)).Until(d =>
                    d.FindElements(_validationBy).Any(e => e.Displayed) ||
                    d.FindElements(_errorsShownBy).Any(e => e.Displayed));
                return true;
            }
            catch (WebDriverTimeoutException) {
                return false;
            }
        }

        // errores devueltos por el API
        public string ReturnErrorsShown() {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text;
        }

        // sobrescribe el valor (sin Clear, que repinta en Blazor) y sale del campo con Tab
        private static void Fill(Func<IWebElement> findElement, string text) {
            for (int i = 0; i < 5; i++) {
                try {
                    var element = findElement();
                    element.Click();
                    element.SendKeys(Keys.Control + "a");
                    if (text == "")
                        element.SendKeys(Keys.Delete);
                    else
                        element.SendKeys(text);
                    element.SendKeys(Keys.Tab);
                    System.Threading.Thread.Sleep(300);
                    return;
                }
                catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(300);
                }
            }
            throw new Exception("Could not fill the field with text: " + text);
        }

        private void ClickSafe(By by) {
            for (int i = 0; i < 5; i++) {
                try {
                    WaitForBeingClickable(by);
                    var element = _driver.FindElement(by);
                    ((IJavaScriptExecutor)_driver).ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});", element);
                    System.Threading.Thread.Sleep(200);
                    element.Click();
                    return;
                }
                catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(500);
                }
                catch (ElementClickInterceptedException) {
                    _output.WriteLine("Click interceptado en " + by + ", usando clic por JS");
                    var element = _driver.FindElement(by);
                    ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", element);
                    return;
                }
            }
            throw new Exception($"Could not click {by}");
        }
    }
}