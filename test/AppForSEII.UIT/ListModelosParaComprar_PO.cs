using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class ListModelosParaComprar_PO : PageObject {

        private const string AddPrefix = "modeloToBuy_";        // botón Añadir de cada fila
        private const string RemovePrefix = "ModeloSelected_";  // botón Quitar del carrito

        private By _nombreBy = By.Id("nombre");
        private By _categoriaBy = By.Id("categoria");
        private By _searchBy = By.Id("SearchModelos");
        private By _buyButtonBy = By.Id("ComprarModelos");
        private By _tableBy = By.Id("TableOfModelos");
        private By _totalPriceBy = By.Id("TotalPrice");
        private By _noModelosBy = By.Id("NoModelos");
        private By _errorMessageBy = By.Id("ErrorMessage");

        public ListModelosParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        private void ClickSafe(By by) {
            for (int i = 0; i < 5; i++) {
                try {
                    WaitForBeingClickable(by);
                    _driver.FindElement(by).Click();
                    return;
                }
                catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(500);
                }
            }
            throw new Exception($"Could not click {by}");
        }

        public void OpenFromMenu(string menuId) => ClickSafe(By.Id(menuId));

        // filtrar por nombre y categoría ("" = Todas)
        public void FilterModelos(string nombreFilter, string categoriaSelected) {
            if (categoriaSelected == "") categoriaSelected = "Todas";

            WaitForBeingVisible(_nombreBy);
            // las categorías se cargan del API al abrir la página: esperamos a que exista la opción
            // antes de escribir nada, porque al terminar de cargar Blazor repinta el formulario
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            wait.Until(d => new SelectElement(d.FindElement(_categoriaBy)).Options
                .Any(o => o.Text.Trim() == categoriaSelected));

            var nombre = _driver.FindElement(_nombreBy);
            nombre.Clear();
            nombre.SendKeys(nombreFilter);

            for (int i = 0; i < 5; i++) {
                try {
                    new SelectElement(_driver.FindElement(_categoriaBy)).SelectByText(categoriaSelected);
                    break;
                }
                catch (StaleElementReferenceException) {
                    System.Threading.Thread.Sleep(300);
                }
            }

            ClickSafe(_searchBy);
            //esperamos a que se recargue la tabla tras llamar al API
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectModelos(List<string> nombres) {
            foreach (var nombre in nombres)
                ClickSafe(By.Id($"{AddPrefix}{nombre}"));
        }

        public void RemoveModelo(string nombre) => ClickSafe(By.Id($"{RemovePrefix}{nombre}"));

        public void BuyModelos() => ClickSafe(_buyButtonBy);

        public bool CheckListOfModelos(List<string[]> expectedModelos) =>
            CheckBodyTable(expectedModelos, _tableBy);

        // con el carrito vacío el botón de comprar está deshabilitado
        public bool CheckBuyNotAvailable() => !_driver.FindElement(_buyButtonBy).Enabled;

        // el total del carrito ("Total: 14,49 €") se actualiza al añadir modelos
        public bool CheckTotalPrice(string price) {
            // deja solo dígitos, coma y punto, y unifica el punto a coma
            string Normalize(string s) =>
                new string(s.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray())
                    .Replace('.', ',').Trim(',');

            var wanted = Normalize(price);
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(d =>
                    d.FindElements(_totalPriceBy).Count > 0 &&
                    Normalize(d.FindElement(_totalPriceBy).Text) == wanted);
                return true;
            }
            catch (WebDriverTimeoutException) {
                var found = _driver.FindElements(_totalPriceBy);
                _output.WriteLine("TotalPrice real: '" + (found.Count > 0 ? found[0].Text : "(no se muestra)") + "'");
                return false;
            }
        }

        // no hay modelos disponibles para los filtros
        public bool CheckNoModelosShown() {
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(d =>
                    d.FindElements(_noModelosBy).Count > 0);
                return true;
            }
            catch (WebDriverTimeoutException) {
                return false;
            }
        }

        public string GetMessageError() {
            WaitForBeingVisible(_errorMessageBy);
            return _driver.FindElement(_errorMessageBy).Text;
        }
    }
}