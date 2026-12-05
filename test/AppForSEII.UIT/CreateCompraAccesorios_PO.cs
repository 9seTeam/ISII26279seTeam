using AppForSEII.UIT.Shared;

namespace AppForSEII2526.UIT.CompraAccesorios {
    public class CreateCompraAccesorios_PO : PageObject {

        private By _nombreBy = By.Id("NombreCliente");
        private By _validationBy = By.CssSelector("li.validation-message");
        private By _errorsShownBy = By.Id("ErrorsShown");
        private By _dialogOkBy = By.Id("Button_DialogOK");
        private IWebElement FindNombre() => _driver.FindElement(_nombreBy);
        private IWebElement FindApellidos() => _driver.FindElement(By.Id("ApellidosCliente"));
        private IWebElement FindDireccionEnvio() => _driver.FindElement(By.Id("DireccionEnvio"));
        private IWebElement FindTelefono() => _driver.FindElement(By.Id("NumeroTelefono"));
        private IWebElement FindMetodoPago() => _driver.FindElement(By.Id("MetodoPago"));

        public CreateCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        // paso 5-6: datos obligatorios del cliente
        public void FillInCompraInfo(string nombre, string apellidos, string direccionEnvio,
            string telefono, string metodoPago) {
            WaitForBeingVisible(_nombreBy);
            //se localiza cada campo justo antes de usarlo, porque Blazor repinta el formulario
            Fill(() => FindNombre(), nombre);
            Fill(() => FindApellidos(), apellidos);
            Fill(() => FindDireccionEnvio(), direccionEnvio);
            Fill(() => FindTelefono(), telefono);

            //"Tarjeta de crédito", "PayPal" o "Bizum"
            SelectElement selectElement = new SelectElement(FindMetodoPago());
            selectElement.SelectByText(metodoPago);
        }

        // flujo alternativo 5 (UC): cambiar la cantidad de un accesorio, se identifica por su Id
        public void FillInCantidad(int cantidad, int accesorioId) {
            var input = _driver.FindElement(By.Id("cantidad_" + accesorioId));
            input.Click();
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(cantidad.ToString());
            input.SendKeys(Keys.Tab);
        }

        // paso 6: Confirmar y pagar (abre el diálogo de confirmación)
        public void PressConfirmarYPagar() {
            //dejamos que termine el repintado de la validación antes de pulsar
            System.Threading.Thread.Sleep(500);
            ClickSafe(By.Id("Submit"));
        }

        // diálogo de confirmación
        public void ConfirmDialog() {
            ClickSafe(_dialogOkBy);
        }

        public void CancelDialog() {
            ClickSafe(By.Id("Button_DialogCancel"));
        }

        // flujo alternativo 7.2: volver a modificar los accesorios
        public void PressModifyAccesorios() {
            ClickSafe(By.Id("ModifyAccesorios"));
        }

        public bool CheckListOfCompraItems(List<string[]> expectedItems) {
            return CheckBodyTable(expectedItems, By.Id("TableOfCompraItems"));
        }

        public bool CheckSubmitDisabled() {
            return !_driver.FindElement(By.Id("Submit")).Enabled;
        }

        // flujo alternativo 7.1: errores de validación del formulario (campos obligatorios).
        // Pueden salir como li.validation-message (DataAnnotations, p. ej. el teléfono) o en
        // #ErrorsShown (mensaje manual de la página, p. ej. "Errors: (*) Please, set your name").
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

        // errores devueltos por el API (stock insuficiente, etc.)
        public string ReturnErrorsShown() {
            WaitForBeingVisible(_errorsShownBy);
            return _driver.FindElement(_errorsShownBy).Text;
        }

        // Escribe sobreescribiendo el valor (sin Clear, que provoca un repintado extra en Blazor)
        // y sale del campo con Tab para que se dispare el @bind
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

        // clic con reintentos: scroll hasta el botón, espera a que sea pulsable y,
        // si algo lo tapa o se repinta, reintenta y como último recurso hace clic por JS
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