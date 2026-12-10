using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservaImpresoras {
    public class DetailReservaImpresoras_PO : PageObject {

        public DetailReservaImpresoras_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }

        private string TextOf(string id) => _driver.FindElement(By.Id(id)).Text.Trim();

        private bool Same(string campo, string actual, string expected) {
            bool ok = string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
            if (!ok)
                _output.WriteLine($"Detalle: {campo} esperado '{expected}' pero es '{actual}'");
            return ok;
        }

        // comprueba los datos de la reserva mostrados en el detalle
        public bool CheckReservaDetail(string nombreApellidos, string direccionFacturacion,
            string metodoPago, string precioTotal) {
            //esperamos a que se cargue el detalle (si hay error sale ErrorMessage en su lugar)
            WaitForBeingVisible(By.Id("NombreApellidos"));

            bool ok = true;
            ok &= Same("Nombre y apellidos", TextOf("NombreApellidos"), nombreApellidos);
            ok &= Same("Dirección de facturación", TextOf("DireccionFacturacion"), direccionFacturacion);
            ok &= Same("Método de pago", TextOf("MetodoPago"), metodoPago);
            ok &= Same("Precio total", TextOf("TotalPrice"), precioTotal);

            //la fecha de la reserva es la de hoy ("dd/MM/yyyy HH:mm:ss")
            var fecha = TextOf("FechaReserva");
            var hoy = DateTime.Now.ToString("dd/MM/yyyy");
            if (!fecha.StartsWith(hoy)) {
                _output.WriteLine($"Detalle: fecha esperada que empiece por '{hoy}' pero es '{fecha}'");
                ok = false;
            }
            return ok;
        }

        // filas: nombre, modelo, tipo, descripción, tiempo, precio kWh, precio reserva, subtotal
        public bool CheckListOfImpresoras(List<string[]> expectedImpresoras) =>
            CheckBodyTable(expectedImpresoras, By.Id("ImpresorasReservadas"));
    }
}