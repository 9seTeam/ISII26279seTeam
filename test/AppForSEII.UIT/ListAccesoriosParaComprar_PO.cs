using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios {
    public class ListAccesoriosParaComprar_PO : PageObject {

        private By _nombreBy = By.Id("nombre");
        private By _categoriaBy = By.Id("categoria");
        private By _searchBy = By.Id("SearchAccesorios");
        private By _buyButtonBy = By.Id("FinalizarCompra");
        private By _tableBy = By.Id("TableOfAccesorios");
        private By _totalPriceBy = By.Id("TotalPrice");
        private By _noAccesoriosBy = By.Id("NoAccesorios");
        private By _stockMessageBy = By.Id("StockMessage");
        private By _errorMessageBy = By.Id("ErrorMessage");

        public ListAccesoriosParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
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

        // AF2.2: filtrar por nombre y categoría ("" = Todas)
        public void FilterAccesorios(string nombreFilter, string categoriaSelected) {
            WaitForBeingVisible(_nombreBy);
            var nombre = _driver.FindElement(_nombreBy);
            nombre.Clear();
            nombre.SendKeys(nombreFilter);

            if (categoriaSelected == "") categoriaSelected = "Todas";
            new SelectElement(_driver.FindElement(_categoriaBy)).SelectByText(categoriaSelected);

            ClickSafe(_searchBy);
            //esperamos a que se recargue la tabla tras llamar al API
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectAccesorios(List<string> nombres) {
            foreach (var nombre in nombres)
                ClickSafe(By.Id($"accesorioToBuy_{nombre}"));
        }

        public void SetCantidad(string nombre, int cantidad) {
            WaitForBeingVisible(By.Id($"cantidad_{nombre}"));
            var input = _driver.FindElement(By.Id($"cantidad_{nombre}"));
            input.Click();
            //seleccionamos todo el valor actual y lo sobrescribimos (sin Clear, que repinta el "1")
            input.SendKeys(Keys.Control + "a");
            input.SendKeys(cantidad.ToString());
            //el @bind se dispara al salir del campo
            input.SendKeys(Keys.Tab);
            //dejamos que Blazor termine de repintar el total
            System.Threading.Thread.Sleep(1000);
        }

        public void RemoveAccesorio(string nombre) => ClickSafe(By.Id($"AccesorioSelected_{nombre}"));

        public void BuyAccesorios() => ClickSafe(_buyButtonBy);

        public bool CheckListOfAccesorios(List<string[]> expectedAccesorios) =>
            CheckBodyTable(expectedAccesorios, _tableBy);

        // AF4: con el carrito vacío el botón Finalizar compra está deshabilitado
        public bool CheckBuyNotAvailable() => !_driver.FindElement(_buyButtonBy).Enabled;

        public bool CheckTotalPrice(string price) {
            // deja solo dígitos, coma y punto, y unifica el punto a coma: "Total: 25.50 €" -> "25,50"
            string Normalize(string s) =>
                new string(s.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray())
                    .Replace('.', ',').Trim(',');

            WaitForBeingVisible(_totalPriceBy);
            var wanted = Normalize(price);
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(d =>
                    Normalize(d.FindElement(_totalPriceBy).Text) == wanted);
                return true;
            }
            catch (WebDriverTimeoutException) {
                _output.WriteLine("TotalPrice real: '" + _driver.FindElement(_totalPriceBy).Text + "'");
                return false;
            }
        }

        // AF2.1: no hay accesorios con stock
        public bool CheckNoAccesoriosShown() => _driver.FindElements(_noAccesoriosBy).Count > 0;

        // AF3.1: aviso de cantidad superior al stock
        public string GetStockMessage() {
            WaitForBeingVisible(_stockMessageBy);
            return _driver.FindElement(_stockMessageBy).Text;
        }

        public string GetMessageError() {
            WaitForBeingVisible(_errorMessageBy);
            return _driver.FindElement(_errorMessageBy).Text;
        }
    }
}