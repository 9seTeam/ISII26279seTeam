using AppForSEII.UIT.Shared;
using AppForSEII2526.UIT.CompraAccesorios;

namespace AppForSEII.UIT.CompraAccesorios {
    public class UCComprarAccesorios_UIT : UC_UIT {

        public UCComprarAccesorios_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            selectaccesorios = new ListAccesoriosParaComprar_PO(_driver, _output);
        }

        //datos de la SeedData
        private const int accesorioId1 = 1;
        private const string accesorioNombre1 = "Boquilla pfa";
        private const string accesorioCategoria1 = "Boquillas";
        private const string accesorioCompat1 = "Resina";
        private const string accesorioStock1 = "20";
        private const string accesorioPrecio1 = "8,50";

        private const int accesorioId2 = 2;
        private const string accesorioNombre2 = "Allen";
        private const string accesorioCategoria2 = "Herramientas";
        private const string accesorioCompat2 = "Universal";
        private const string accesorioStock2 = "10";
        private const string accesorioPrecio2 = "25,00";

        private const string accesorioNombre3 = "LimpiaFull";
        private const string accesorioCategoria3 = "KitsLimpieza";
        private const string accesorioCompat3 = "Universal";
        private const string accesorioStock3 = "15";
        private const string accesorioPrecio3 = "18,00";

        private const string nombreCliente = "Elena";
        private const string apellidosCliente = "Navarro Martínez";
        private const string direccion = "Calle Mayor 3, Albacete";
        private const string telefono = "600123456";

        //mensajes de error de la página (AF7.1)
        private const string errorNombre = "Please, set your name";
        private const string errorApellidos = "Please, set your surname"; 
        private const string errorDireccion = "Please, set your address";    
        private const string errorTelefono = "The NumeroTelefono field is required.";

        private ListAccesoriosParaComprar_PO selectaccesorios;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForComprarAccesorios_UIT() {
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            selectaccesorios.OpenFromMenu("CompraAccesorios");
        }

        // AF2.2: filtrar por nombre y categoría
        [Theory]
        [InlineData(accesorioNombre1, accesorioCategoria1, accesorioCompat1, accesorioStock1, accesorioPrecio1, "Boquilla", "")]
        [InlineData(accesorioNombre2, accesorioCategoria2, accesorioCompat2, accesorioStock2, accesorioPrecio2, "", accesorioCategoria2)]
        [InlineData(accesorioNombre3, accesorioCategoria3, accesorioCompat3, accesorioStock3, accesorioPrecio3, "Limpia", accesorioCategoria3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF2_2_filteringByNombreAndCategoria(string nombre, string categoria, string compat,
            string stock, string precio, string filterNombre, string filterCategoria) {
            //Arrange
            var expectedAccesorios = new List<string[]> { new string[] { nombre, categoria, compat, stock, precio + " €" }, };
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.FilterAccesorios(filterNombre, filterCategoria);
            //Assert
            Assert.True(selectaccesorios.CheckListOfAccesorios(expectedAccesorios));
        }

        // AF2.1: no hay accesorios con stock
        [Fact(Skip = "First set CantidadDisponible = 0 for all the accesorios using a script on dbo.Accesorios")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF2_1_NoAccesoriosAvailable() {
            //Act
            InitialStepsForComprarAccesorios_UIT();
            //Assert
            Assert.True(selectaccesorios.CheckNoAccesoriosShown(), "The message of no accesorios should be shown");
        }

        // AF3.1: cantidad superior al stock (Allen tiene 10 unidades)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF3_1_QuantityOverStock() {
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre2 });
            selectaccesorios.SetCantidad(accesorioNombre2, 11);
            //Assert: se notifica la cantidad máxima disponible
            Assert.Contains(accesorioStock2, selectaccesorios.GetStockMessage());
        }

        // AF4: sin accesorios en el carrito no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF4_BuyButtonNotAvailable() {
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1 });
            selectaccesorios.RemoveAccesorio(accesorioNombre1);
            //Assert
            Assert.True(selectaccesorios.CheckBuyNotAvailable(), "Finalizar compra should not be available");
        }

        // AF5: modificar la cantidad actualiza el precio total (3 x 8,50 = 25,50)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF5_ModifyQuantity() {
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1 });
            selectaccesorios.SetCantidad(accesorioNombre1, 3);
            //Assert
            Assert.True(selectaccesorios.CheckTotalPrice("25,50"));
        }

        // AF7.1: datos obligatorios sin rellenar
        [Theory]
        [InlineData("", apellidosCliente, direccion, telefono, errorNombre)]
        [InlineData(nombreCliente, "", direccion, telefono, errorApellidos)]
        [InlineData(nombreCliente, apellidosCliente, "", telefono, errorDireccion)]
        [InlineData(nombreCliente, apellidosCliente, direccion, "", errorTelefono)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF7_1_testingErrorsMandatorydata(string nombre, string apellidos, string direccionEnvio,
            string tel, string expectedMessageError) {
            //Arrange
            var createcompra = new CreateCompraAccesorios_PO(_driver, _output);
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1 });
            selectaccesorios.BuyAccesorios();
            createcompra.FillInCompraInfo(nombre, apellidos, direccionEnvio, tel, "Tarjeta de crédito");
            createcompra.PressConfirmarYPagar();
            //Assert: el mensaje esperado está dentro de los errores mostrados
            var actualError = createcompra.ReturnValidationError();
            Assert.Contains(expectedMessageError, actualError, StringComparison.OrdinalIgnoreCase);
        }

        // AF7.2: modificar los accesorios seleccionados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_AF7_2_ModifyCompraItems() {
            //Arrange
            var createcompra = new CreateCompraAccesorios_PO(_driver, _output);
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1, accesorioNombre3 });
            selectaccesorios.BuyAccesorios();
            createcompra.PressModifyAccesorios();
            //quitamos LimpiaFull del carrito
            selectaccesorios.RemoveAccesorio(accesorioNombre3);
            selectaccesorios.BuyAccesorios();
            //Assert: la lista de accesorios cambia
            var expectedItems = new List<string[]> { new string[] { accesorioNombre1, accesorioCategoria1, accesorioCompat1 }, };
            Assert.True(createcompra.CheckListOfCompraItems(expectedItems));
        }

        // Flujo principal con los tres métodos de pago
        [Theory]
        [InlineData("Tarjeta de crédito", "TarjetaCredito")]
        [InlineData("PayPal", "PayPal")]
        [InlineData("Bizum", "Bizum")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_BasicFlow(string metodoPagoTexto, string metodoPagoEnum) {
            //Arrange
            var createcompra = new CreateCompraAccesorios_PO(_driver, _output);
            var detailcompra = new DetailCompraAccesorios_PO(_driver, _output);
            //Act
            InitialStepsForComprarAccesorios_UIT();
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1 });
            selectaccesorios.BuyAccesorios();
            createcompra.FillInCompraInfo(nombreCliente, apellidosCliente, direccion, telefono, metodoPagoTexto);
            createcompra.PressConfirmarYPagar();
            createcompra.ConfirmDialog();
            //Assert
            Assert.True(detailcompra.CheckCompraDetail(nombreCliente + " " + apellidosCliente, direccion, telefono,
                metodoPagoEnum, DateTime.Now, accesorioPrecio1 + " €"),
                "Error: detail of the compra is not as expected");

            var expectedItems = new List<string[]> {
                new string[] { accesorioNombre1, accesorioCategoria1, accesorioCompat1, "1", accesorioPrecio1 + " €", accesorioPrecio1 + " €" }, };
            Assert.True(detailcompra.CheckListOfAccesorios(expectedItems),
                "Error: accesorios of the compra are not as expected");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_ACC_EXAMENSPRINT3(){
            var createcompra = new CreateCompraAccesorios_PO(_driver, _output);
            var detailcompra = new DetailCompraAccesorios_PO(_driver, _output);
            InitialStepsForComprarAccesorios_UIT();

            //filtrar por categoria
            selectaccesorios.FilterAccesorios("",accesorioCategoria1);
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre1 });
            Thread.Sleep(500);
            //Ponemos dos unidades
            selectaccesorios.SetCantidad(accesorioNombre1, 2);
            Thread.Sleep(500);
            //Filtrar por nombre
            selectaccesorios.FilterAccesorios("LimpiaFull","");
            selectaccesorios.SelectAccesorios(new List<string> { accesorioNombre3 });
            Thread.Sleep(500);
            //Modificar y eliminar el primero
            selectaccesorios.BuyAccesorios();
            createcompra.PressModifyAccesorios();
            selectaccesorios.RemoveAccesorio(accesorioNombre1);
            Thread.Sleep(500);
            //Comprarlo
            selectaccesorios.BuyAccesorios();
            createcompra.FillInCompraInfo(nombreCliente, apellidosCliente, direccion, telefono, "PayPal");
            createcompra.PressConfirmarYPagar();
            createcompra.ConfirmDialog();
            Thread.Sleep(500);

            var expectedItems = new List<string[]> {
                new string[] { accesorioNombre3, accesorioCategoria3, accesorioCompat3, "1", accesorioPrecio3 + " €", accesorioPrecio3 + " €" }, };

            Assert.True(detailcompra.CheckCompraDetail(nombreCliente + " " + apellidosCliente, direccion, telefono, "PayPal", DateTime.Now, accesorioPrecio3 + " €"),
                "Error: detail of the compra is not as expected");

            Assert.True(detailcompra.CheckListOfAccesorios(expectedItems),
                "Error: accesorios of the compra are not as expected");
        }
    }
}