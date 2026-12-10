using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservaImpresoras {
    public class ListImpresorasParaReservar_PO : PageObject {

        private const string AddPrefix = "impresoraToReserve_";   // botón Añadir de cada fila
        private const string RemovePrefix = "ImpresoraSelected_"; // botón Quitar de la reserva

        private By _nombreBy = By.Id("nombre");
        private By _tipoBy = By.Id("tipo");
        private By _searchBy = By.Id("SearchImpresoras");
        private By _reserveButtonBy = By.Id("ReservarImpresoras");
        private By _tableBy = By.Id("TableOfImpresoras");
        private By _totalPriceBy = By.Id("TotalPrice");
        private By _noImpresorasBy = By.Id("NoImpresoras");
        private By _errorMessageBy = By.Id("ErrorMessage");

        public ListImpresorasParaReservar_PO(IWebDriver driver, ITestOutputHelper output)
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

        // filtrar por nombre y tipo ("" = Todos)
        public void FilterImpresoras(string nombreFilter, string tipoSelected) {
            WaitForBeingVisible(_nombreBy);
            var nombre = _driver.FindElement(_nombreBy);
            nombre.Clear();
            nombre.SendKeys(nombreFilter);

            if (tipoSelected == "") tipoSelected = "Todos";
            new SelectElement(_driver.FindElement(_tipoBy)).SelectByText(tipoSelected);

            ClickSafe(_searchBy);
            //esperamos a que se recargue la tabla tras llamar al API
            System.Threading.Thread.Sleep(2000);
        }

        public void SelectImpresoras(List<string> nombres) {
            foreach (var nombre in nombres)
                ClickSafe(By.Id($"{AddPrefix}{nombre}"));
        }

        public void RemoveImpresora(string nombre) => ClickSafe(By.Id($"{RemovePrefix}{nombre}"));

        public void ReserveImpresoras() => ClickSafe(_reserveButtonBy);

        public bool CheckListOfImpresoras(List<string[]> expectedImpresoras) =>
            CheckBodyTable(expectedImpresoras, _tableBy);

        // con la reserva vacía el botón de reservar está deshabilitado
        public bool CheckReserveNotAvailable() => !_driver.FindElement(_reserveButtonBy).Enabled;

        // el total de la reserva ("Total: 12,50 €") se actualiza al añadir impresoras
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

        // no hay impresoras disponibles para los filtros
        public bool CheckNoImpresorasShown() {
            try {
                new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(d =>
                    d.FindElements(_noImpresorasBy).Count > 0);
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