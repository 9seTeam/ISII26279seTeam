using AppForSEII.UIT.Shared;

namespace AppForSEII.UIT.ReservaImpresoras {
    public class UCReservarImpresoras_UIT : UC_UIT {

        public UCReservarImpresoras_UIT(ITestOutputHelper output) : base(output) {
            Initial_step_opening_the_web_page();
            selectimpresoras = new ListImpresorasParaReservar_PO(_driver, _output);
        }

        //datos de la SeedData
        private const string impresoraNombre1 = "HP";
        private const string impresoraModelo1 = "HP V2";
        private const string impresoraTipo1 = "Filamento";
        private const string impresoraDesc1 = "Impresora de sobremesa, ideal para tener en casa";
        private const string impresoraKwh1 = "0,25";
        private const string impresoraReserva1 = "5,00";

        private const string impresoraNombre2 = "Lenovo";
        private const string impresoraModelo2 = "Lenovo X";
        private const string impresoraTipo2 = "Resina";
        private const string impresoraDesc2 = "Impresora de resina de alta precisión";
        private const string impresoraKwh2 = "0,30";
        private const string impresoraReserva2 = "7,50";

        private const string impresoraNombre3 = "Prink";
        private const string impresoraModelo3 = "Prink MK4";
        private const string impresoraTipo3 = "Polimero";
        private const string impresoraDesc3 = "Impresora de gama alta para polímeros técnicos";
        private const string impresoraKwh3 = "0,35";
        private const string impresoraReserva3 = "9,00";

        private const string nombreCliente = "Elena";
        private const string apellidosCliente = "Navarro Martínez";
        private const string direccion = "Calle Mayor 3, Albacete";

        private ListImpresorasParaReservar_PO selectimpresoras;

        private void Precondition_perform_login() {
            Perform_login("elena@uclm.es", "Password1234%");
        }

        private void InitialStepsForReservarImpresoras_UIT() {
            Precondition_perform_login();
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElements(By.CssSelector(".loading, .spinner")).Count == 0);
            selectimpresoras.OpenFromMenu("ReservaImpresoras");
        }

        // AF2.2: filtrar por nombre y tipo
        [Theory]
        [InlineData(impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, impresoraKwh1, impresoraReserva1, "HP", "")]
        [InlineData(impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, impresoraKwh2, impresoraReserva2, "", impresoraTipo2)]
        [InlineData(impresoraNombre3, impresoraModelo3, impresoraTipo3, impresoraDesc3, impresoraKwh3, impresoraReserva3, "Prin", impresoraTipo3)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF2_2_filteringByNombreAndTipo(string nombre, string modelo, string tipo, string descripcion,
            string kwh, string reserva, string filterNombre, string filterTipo) {
            //Arrange: columnas Nombre, Modelo, Tipo, Descripción, Precio kWh, Precio reserva
            var expectedImpresoras = new List<string[]> {
                new string[] { nombre, modelo, tipo, descripcion, kwh + " €", reserva + " €" }, };
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.FilterImpresoras(filterNombre, filterTipo);
            //Assert
            Assert.True(selectimpresoras.CheckListOfImpresoras(expectedImpresoras));
        }

        // AF2.1: no hay impresoras para los filtros indicados
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF2_1_NoImpresorasAvailable() {
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.FilterImpresoras("NoExisteEstaImpresora", "");
            //Assert
            Assert.True(selectimpresoras.CheckNoImpresorasShown(), "The message of no impresoras should be shown");
        }

        // AF3: el total de la reserva es la suma de las impresoras añadidas (5,00 + 7,50 = 12,50, una hora cada una)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF3_TotalPriceOfCart() {
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1, impresoraNombre2 });
            //Assert
            Assert.True(selectimpresoras.CheckTotalPrice("12,50"));
        }

        // AF4: sin impresoras en la reserva no se puede continuar
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF4_ReserveButtonNotAvailable() {
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1 });
            selectimpresoras.RemoveImpresora(impresoraNombre1);
            //Assert
            Assert.True(selectimpresoras.CheckReserveNotAvailable(), "Reservar impresoras should not be available");
        }

        // AF5: modificar el tiempo de reserva actualiza el subtotal y el total (2 horas x 5,00 = 10,00)
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF5_ModifyTiempoReserva() {
            //Arrange
            var createreserva = new CreateReservaImpresoras_PO(_driver, _output);
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1 });
            selectimpresoras.ReserveImpresoras();
            createreserva.SetTiempoReserva(impresoraNombre1, "2 horas");
            //Assert
            Assert.Equal("10,00 €", createreserva.GetSubtotal(impresoraNombre1));
            Assert.True(createreserva.CheckTotalPrice("10,00"));
        }

        // AF7.1: datos obligatorios sin rellenar (se muestra un error y no se llega al detalle)
        [Theory]
        [InlineData("", apellidosCliente, direccion)]
        [InlineData(nombreCliente, "", direccion)]
        [InlineData(nombreCliente, apellidosCliente, "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF7_1_testingErrorsMandatorydata(string nombre, string apellidos, string direccionFacturacion) {
            //Arrange
            var createreserva = new CreateReservaImpresoras_PO(_driver, _output);
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1 });
            selectimpresoras.ReserveImpresoras();
            createreserva.FillInReservaInfo(nombre, apellidos, direccionFacturacion, "Tarjeta de crédito");
            createreserva.PressConfirmarYPagar();
            //Assert
            var actualError = createreserva.ReturnValidationError();
            _output.WriteLine("Error mostrado: '" + actualError + "'");
            Assert.False(string.IsNullOrWhiteSpace(actualError), "Debería mostrarse un error de datos obligatorios");
            Assert.DoesNotContain("detailreservaimpresora", _driver.Url.ToLower());
        }

        // AF7.2: modificar las impresoras seleccionadas
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_AF7_2_ModifyReservaItems() {
            //Arrange
            var createreserva = new CreateReservaImpresoras_PO(_driver, _output);
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1, impresoraNombre2 });
            selectimpresoras.ReserveImpresoras();
            createreserva.PressModifyImpresoras();
            //quitamos Lenovo de la reserva
            selectimpresoras.RemoveImpresora(impresoraNombre2);
            selectimpresoras.ReserveImpresoras();
            //Assert: la lista de impresoras cambia
            var expectedItems = new List<string[]> { new string[] { impresoraNombre1, impresoraModelo1, impresoraTipo1 }, };
            Assert.True(createreserva.CheckListOfReservaItems(expectedItems));
        }

        // Flujo principal con los tres métodos de pago (la reserva se guarda de verdad, 1 hora por defecto)
        [Theory]
        [InlineData("Tarjeta de crédito", "TarjetaCredito")]
        [InlineData("PayPal", "PayPal")]
        [InlineData("Bizum", "Bizum")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_BasicFlow(string metodoPagoTexto, string metodoPagoEnum) {
            //Arrange
            var createreserva = new CreateReservaImpresoras_PO(_driver, _output);
            var detailreserva = new DetailReservaImpresoras_PO(_driver, _output);
            //Act
            InitialStepsForReservarImpresoras_UIT();
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1 });
            selectimpresoras.ReserveImpresoras();
            createreserva.FillInReservaInfo(nombreCliente, apellidosCliente, direccion, metodoPagoTexto);
            createreserva.PressConfirmarYPagar();
            createreserva.ConfirmDialog();
            //Assert
            Assert.True(detailreserva.CheckReservaDetail(nombreCliente + " " + apellidosCliente, direccion,
                metodoPagoEnum, impresoraReserva1 + " €"),
                "Error: detail of the reserva is not as expected");

            //columnas: nombre, modelo, tipo, descripción, tiempo, precio kWh, precio reserva, subtotal
            var expectedItems = new List<string[]> {
                new string[] { impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, "UnaHora",
                    impresoraKwh1 + " €", impresoraReserva1 + " €", impresoraReserva1 + " €" }, };
            Assert.True(detailreserva.CheckListOfImpresoras(expectedItems),
                "Error: impresoras of the reserva are not as expected");
        }


        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC_IMP_ExamenSprint3(){
          
            var createreserva = new CreateReservaImpresoras_PO(_driver, _output);
            var detailreserva = new DetailReservaImpresoras_PO(_driver, _output);
           
            InitialStepsForReservarImpresoras_UIT();

            selectimpresoras.FilterImpresoras(impresoraNombre1, "");
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre1 });

            selectimpresoras.FilterImpresoras("", impresoraTipo2);
            selectimpresoras.SelectImpresoras(new List<string> { impresoraNombre2 });

            selectimpresoras.ReserveImpresoras();

            createreserva.PressModifyImpresoras();
    
            selectimpresoras.RemoveImpresora(impresoraNombre1);

            selectimpresoras.ReserveImpresoras();

            createreserva.FillInReservaInfo(nombreCliente, apellidosCliente, direccion, "Bizum");
            createreserva.PressConfirmarYPagar();
            createreserva.ConfirmDialog();

            var expectedItems2 = new List<string[]> {
                new string[] { impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, "UnaHora",
                    impresoraKwh2 + " €", impresoraReserva2 + " €", impresoraReserva2 + " €" }, };
            Assert.True(detailreserva.CheckListOfImpresoras(expectedItems2),
                "Error: impresoras of the reserva are not as expected");

        }
    }
}