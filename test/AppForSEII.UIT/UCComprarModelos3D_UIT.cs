using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.CompraModelos3D {
    public class UCComprarModelos3D_UIT : UC_UIT {

        public UCComprarModelos3D_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            selectmodelos = new ListModelosParaComprar_PO(_driver, _output);
        }

        //datos de la SeedData
        private const string modeloNombre1 = "Dragon articulado";
        private const string modeloCategoria1 = "Miniaturas";
        private const string modeloLicencia1 = "Uso personal";
        private const string modeloFormato1 = "STL";
        private const string modeloPrecio1 = "9,99";

        private const string modeloNombre2 = "Torre de Pisa figura";
        private const string modeloCategoria2 = "Decoracion";
        private const string modeloLicencia2 = "Uso personal";
        private const string modeloFormato2 = "OBJ";
        private const string modeloPrecio2 = "4,50";

        private const string modeloNombre3 = "Pack figuras ajedrez";
        private const string modeloCategoria3 = "Miniaturas";
        private const string modeloLicencia3 = "Licencia temporal";
        private const string modeloFormato3 = "TresMF";
        private const string modeloPrecio3 = "14,90";

        private const string nombreCliente = "Elena";
        private const string apellidosCliente = "Navarro Martínez";
        private const string correoCliente = "elena@uclm.es";
        private const string direccion = "Calle Mayor 3, Albacete";
        private const string descripcion = "Compra de prueba";

        private ListModelosParaComprar_PO selectmodelos;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForComprarModelos3D_UIT() {
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            selectmodelos.OpenFromMenu("CompraModelos3D");
        }

        // AF2.2: filtrar por nombre y categoría
        [Theory]
        [InlineData(modeloNombre1, modeloCategoria1, modeloLicencia1, modeloFormato1, modeloPrecio1, "Dragon", "")]
        [InlineData(modeloNombre2, modeloCategoria2, modeloLicencia2, modeloFormato2, modeloPrecio2, "", modeloCategoria2)]
        [InlineData(modeloNombre3, modeloCategoria3, modeloLicencia3, modeloFormato3, modeloPrecio3, "Pack", modeloCategoria3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF2_2_filteringByNombreAndCategoria(string nombre, string categoria, string licencia,
            string formato, string precio, string filterNombre, string filterCategoria) {
            //Arrange: columnas Nombre, Categoría, Licencia, Formato, Precio
            var expectedModelos = new List<string[]> { new string[] { nombre, categoria, licencia, formato, precio + " €" }, };
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.FilterModelos(filterNombre, filterCategoria);
            //Assert
            Assert.True(selectmodelos.CheckListOfModelos(expectedModelos));
        }

        // AF2.1: no hay modelos para los filtros indicados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF2_1_NoModelosAvailable() {
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.FilterModelos("NoExisteEsteModelo", "");
            //Assert
            Assert.True(selectmodelos.CheckNoModelosShown(), "The message of no modelos should be shown");
        }

        // AF3: el total del carrito es la suma de los modelos añadidos (9,99 + 4,50 = 14,49)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF3_TotalPriceOfCart() {
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1, modeloNombre2 });
            //Assert
            Assert.True(selectmodelos.CheckTotalPrice("14,49"));
        }

        // AF4: sin modelos en el carrito no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF4_BuyButtonNotAvailable() {
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1 });
            selectmodelos.RemoveModelo(modeloNombre1);
            //Assert
            Assert.True(selectmodelos.CheckBuyNotAvailable(), "Comprar modelos should not be available");
        }

        // AF5: modificar el número de licencias actualiza el subtotal y el total (3 x 9,99 = 29,97)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF5_ModifyLicencias() {
            //Arrange
            var createcompra = new CreateCompraModelos3D_PO(_driver, _output);
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1 });
            selectmodelos.BuyModelos();
            createcompra.SetLicencias(modeloNombre1, 3);
            //Assert
            Assert.Equal("29,97 €", createcompra.GetSubtotal(modeloNombre1));
            Assert.True(createcompra.CheckTotalPrice("29,97"));
        }

        // AF7.1: datos obligatorios sin rellenar (se muestra un error y no se llega al detalle)
        [Theory]
        [InlineData("", apellidosCliente, direccion)]
        [InlineData(nombreCliente, "", direccion)]
        [InlineData(nombreCliente, apellidosCliente, "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF7_1_testingErrorsMandatorydata(string nombre, string apellidos, string direccionFacturacion) {
            //Arrange
            var createcompra = new CreateCompraModelos3D_PO(_driver, _output);
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1 });
            selectmodelos.BuyModelos();
            createcompra.FillInCompraInfo(nombre, apellidos, direccionFacturacion, "", "Tarjeta de crédito");
            createcompra.PressConfirmarYPagar();
            //Assert
            var actualError = createcompra.ReturnValidationError();
            _output.WriteLine("Error mostrado: '" + actualError + "'");
            Assert.False(string.IsNullOrWhiteSpace(actualError), "Debería mostrarse un error de datos obligatorios");
            Assert.DoesNotContain("detailcompramodelo3d", _driver.Url.ToLower());
        }

        // AF7.2: modificar los modelos seleccionados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_AF7_2_ModifyCompraItems() {
            //Arrange
            var createcompra = new CreateCompraModelos3D_PO(_driver, _output);
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1, modeloNombre2 });
            selectmodelos.BuyModelos();
            createcompra.PressModifyModelos();
            //quitamos la Torre de Pisa del carrito
            selectmodelos.RemoveModelo(modeloNombre2);
            selectmodelos.BuyModelos();
            //Assert: la lista de modelos cambia
            var expectedItems = new List<string[]> { new string[] { modeloNombre1, modeloCategoria1, modeloFormato1 }, };
            Assert.True(createcompra.CheckListOfCompraItems(expectedItems));
        }

        // Flujo principal con los dos métodos de pago de la página (la compra se guarda de verdad)
        [Theory]
        [InlineData("Tarjeta de crédito", "TarjetaCredito")]
        [InlineData("PayPal", "PayPal")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_BasicFlow(string metodoPagoTexto, string metodoPagoEnum) {
            //Arrange
            var createcompra = new CreateCompraModelos3D_PO(_driver, _output);
            var detailcompra = new DetailCompraModelos3D_PO(_driver, _output);
            //Act
            InitialStepsForComprarModelos3D_UIT();
            selectmodelos.SelectModelos(new List<string> { modeloNombre1 });
            selectmodelos.BuyModelos();
            createcompra.FillInCompraInfo(nombreCliente, apellidosCliente, direccion, descripcion, metodoPagoTexto);
            createcompra.PressConfirmarYPagar();
            createcompra.ConfirmDialog();
            //Assert
            Assert.True(detailcompra.CheckCompraDetail(nombreCliente + " " + apellidosCliente, correoCliente,
                direccion, descripcion, metodoPagoEnum, modeloPrecio1 + " €"),
                "Error: detail of the compra is not as expected");

            //columnas: nombre, categoría, formato, licencias, precio por licencia, subtotal
            var expectedItems = new List<string[]> {
                new string[] { modeloNombre1, modeloCategoria1, modeloFormato1, "1", modeloPrecio1 + " €", modeloPrecio1 + " €" }, };
            Assert.True(detailcompra.CheckListOfModelos(expectedItems),
                "Error: modelos of the compra are not as expected");
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_MOD_Examen_Sprint3() {
            //Arrange
            var createcompra = new CreateCompraModelos3D_PO(_driver, _output);
            var detailcompra = new DetailCompraModelos3D_PO(_driver, _output);
            //Act
            InitialStepsForComprarModelos3D_UIT();

            selectmodelos.FilterModelos("Dragon","");
            selectmodelos.SelectModelos(new List<string> {"Dragon articulado"});

            selectmodelos.FilterModelos("","Decoracion");
            selectmodelos.SelectModelos(new List<string> {"Torre de Pisa figura"});

            selectmodelos.BuyModelos();
            createcompra.PressModifyModelos();
            //quitamos el primero
            selectmodelos.RemoveModelo("Dragon articulado");

            selectmodelos.BuyModelos();
            createcompra.FillInCompraInfo(nombreCliente, apellidosCliente, direccion, "Compra de examen", "PayPal");
            createcompra.PressConfirmarYPagar();
            createcompra.ConfirmDialog();

            var expectedItems = new List<string[]> {
                new string[] { modeloNombre2, modeloCategoria2, modeloFormato2, "1", modeloPrecio2 + " €", modeloPrecio2 + " €" }, };

            //Assert
            Assert.True(detailcompra.CheckCompraDetail(nombreCliente + " " + apellidosCliente, correoCliente,
                direccion, "Compra de examen", "PayPal", modeloPrecio2 + " €"),
                "Error: detail of the compra is not as expected");
            
            Assert.True(detailcompra.CheckListOfModelos(expectedItems),
                "Error: modelos of the compra are not as expected");
        }
    }
}