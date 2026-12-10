using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraAccesorios {
    public class DetailCompraAccesorios_PO : PageObject {
        public DetailCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output) : base(driver, output) {
        }

        public bool CheckCompraDetail(string nombreApellidos, string direccionEnvio, string telefono,
            string metodoPago, DateTime fechaCompra, string totalPrice) {
            WaitForBeingVisible(By.Id("TotalPrice"));
            bool result = true;
            result = result && _driver.FindElement(By.Id("NombreApellidos")).Text.Contains(nombreApellidos);
            result = result && _driver.FindElement(By.Id("DireccionEnvio")).Text.Contains(direccionEnvio);
            result = result && _driver.FindElement(By.Id("NumeroTelefono")).Text.Contains(telefono);
            result = result && _driver.FindElement(By.Id("MetodoPago")).Text.Contains(metodoPago);
            result = result && _driver.FindElement(By.Id("TotalPrice")).Text.Contains(totalPrice);

            var actualFecha = DateTime.ParseExact(_driver.FindElement(By.Id("FechaCompra")).Text,
                "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            result = result && (Math.Abs((actualFecha - fechaCompra).TotalMinutes) < 1);

            return result;
        }

        public bool CheckListOfAccesorios(List<string[]> expectedItems) {
            return CheckBodyTable(expectedItems, By.Id("AccesoriosComprados"));
        }

        // la compra no existe o es de otro usuario
        public bool CheckErrorMessage(string expectedError) {
            WaitForBeingVisible(By.Id("ErrorMessage"));
            return _driver.FindElement(By.Id("ErrorMessage")).Text.Contains(expectedError);
        }
    }
}