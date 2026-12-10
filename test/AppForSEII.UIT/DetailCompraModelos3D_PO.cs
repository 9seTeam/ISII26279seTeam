using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class DetailCompraModelos3D_PO : PageObject {

        public DetailCompraModelos3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) {
        }


        private string TextOf(string id) => _driver.FindElement(By.Id(id)).Text.Trim();

        private bool Same(string campo, string actual, string expected) {
            bool ok = string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
            if (!ok)
                _output.WriteLine($"Detalle: {campo} esperado '{expected}' pero es '{actual}'");
            return ok;
        }

        // comprueba los datos de la compra mostrados en el detalle
        public bool CheckCompraDetail(string nombreApellidos, string correo, string direccionFacturacion,
            string descripcion, string metodoPago, string precioTotal) {
            //esperamos a que se cargue el detalle (si hay error sale ErrorMessage en su lugar)
            WaitForBeingVisible(By.Id("NombreApellidos"));

            bool ok = true;
            ok &= Same("Nombre y apellidos", TextOf("NombreApellidos"), nombreApellidos);
            ok &= Same("Correo", TextOf("CorreoElectronico"), correo);
            ok &= Same("Dirección de facturación", TextOf("DireccionFacturacion"), direccionFacturacion);
            ok &= Same("Descripción", TextOf("Descripcion"), descripcion);
            ok &= Same("Método de pago", TextOf("MetodoPago"), metodoPago);
            ok &= Same("Precio total", TextOf("TotalPrice"), precioTotal);

            //la fecha de la compra es la de hoy ("dd/MM/yyyy HH:mm:ss")
            var fecha = TextOf("FechaCompra");
            var hoy = DateTime.Now.ToString("dd/MM/yyyy");
            if (!fecha.StartsWith(hoy)) {
                _output.WriteLine($"Detalle: fecha esperada que empiece por '{hoy}' pero es '{fecha}'");
                ok = false;
            }
            return ok;
        }

        // filas: nombre, categoría, formato, licencias, precio por licencia, subtotal
        public bool CheckListOfModelos(List<string[]> expectedModelos) =>
            CheckBodyTable(expectedModelos, By.Id("ModelosComprados"));
    }
}