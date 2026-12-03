using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ReservaImpresoraDTOs;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.ReservaImpresorasController_test
{
    public class CreateReservaImpresora_test : AppForSEII4SqliteUT
    {
        private const string _userName = "elena@uclm.es";
        private const string _nombre = "Elena";
        private const string _apellidos = "Navarro Martínez";
        private const string _direccion = "Calle Mayor 3, Albacete";

        private const string _impresora1Nombre = "HP";
        private const string _impresora2Nombre = "Lenovo";

        public CreateReservaImpresora_test()
        {
            var impresoras = new List<Impresora3D>() {
                new Impresora3D(_impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", 0.25m, 5.00m),
                new Impresora3D(_impresora2Nombre, "Lenovo X", TipoImpresora.Resina, "Impresora de resina", 0.30m, 7.50m),
            };

            Cliente cliente = new Cliente("1", "Elena", "Navarro Martínez", _userName, _direccion);

            _context.Clientes.Add(cliente);
            _context.AddRange(impresoras);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_CreateReservaImpresora()
        {
            var reservaSinItems = new ReservaImpresorasCreateDTO(_userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>());

            var reservaItemRepetido = new ReservaImpresorasCreateDTO(_userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", TiempoReserva.UnaHora, 0.25m, 5.00m, 5.00m),
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", TiempoReserva.DosHoras, 0.25m, 5.00m, 10.00m) });

            var reservaUsuarioNoRegistrado = new ReservaImpresorasCreateDTO("victor.lopez@uclm.es", _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", TiempoReserva.UnaHora, 0.25m, 5.00m, 5.00m) });

            var reservaImpresoraNoExiste = new ReservaImpresorasCreateDTO(_userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(99, "Impresora inexistente", "X", TipoImpresora.Filamento, "X", TiempoReserva.UnaHora, 0m, 0m, 0m) });

            var reservaTiempoNoValido = new ReservaImpresorasCreateDTO(_userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", (TiempoReserva)99, 0.25m, 5.00m, 5.00m) });

            var reservaNombreNoValido = new ReservaImpresorasCreateDTO(_userName, "Al", _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", (TiempoReserva)99, 0.25m, 5.00m, 5.00m) });


            var allTests = new List<object[]>
            {             //input for CreateReservaImpresora - Error expected
                new object[] { reservaSinItems, "Error! You must include at least one impresora to be reserved" },
                new object[] { reservaItemRepetido, "Error! An impresora cannot appear more than once" },
                new object[] { reservaUsuarioNoRegistrado, "Error! UserName is not registered" },
                new object[] { reservaImpresoraNoExiste, "Error! Impresora with id 99 does not exist" },
                new object[] { reservaTiempoNoValido, "Error! The reservation time of 'HP' is not valid" },
                new object[] { reservaNombreNoValido, "¡Error! El nombre debe tener al menos 3 caracteres"}
            };

            return allTests;
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateReservaImpresora))]
        public async Task CreateReservaImpresora_Error_test(ReservaImpresorasCreateDTO reservaDTO, string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaImpresorasController>>();
            ILogger<ReservaImpresorasController> logger = mock.Object;
            var controller = new ReservaImpresorasController(_context, logger);

            // Act
            var result = await controller.CreateReservaImpresora(reservaDTO);

            //Assert
            //we check that the response type is BadRequest and obtain the error returned
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var problemDetails = Assert.IsType<ValidationProblemDetails>(badRequestResult.Value);

            var errorActual = problemDetails.Errors.First().Value[0];

            //we check that the expected error message and actual are the same
            Assert.StartsWith(errorExpected, errorActual);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task CreateReservaImpresora_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaImpresorasController>>();
            ILogger<ReservaImpresorasController> logger = mock.Object;
            var controller = new ReservaImpresorasController(_context, logger);

            //the client only sends the id and the reservation time of each impresora, the rest is replaced by the database data
            var reservaDTO = new ReservaImpresorasCreateDTO(_userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, "string", "string", TipoImpresora.Polimero, "string", TiempoReserva.UnDia, 0m, 0m, 0m),
                    new ReservaImpresoraItemDTO(2, "string", "string", TipoImpresora.Polimero, "string", TiempoReserva.DosHoras, 0m, 0m, 0m) });

            //HP one day = 24 hours x 5,00 = 120,00 and Lenovo two hours = 2 x 7,50 = 15,00
            var expectedReservaDetailDTO = new ReservaImpresoraDetailDTO(1, DateTime.Now, _userName, _nombre, _apellidos,
                _direccion, MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>() {
                    new ReservaImpresoraItemDTO(1, _impresora1Nombre, "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", TiempoReserva.UnDia, 0.25m, 5.00m, 120.00m),
                    new ReservaImpresoraItemDTO(2, _impresora2Nombre, "Lenovo X", TipoImpresora.Resina, "Impresora de resina", TiempoReserva.DosHoras, 0.30m, 7.50m, 15.00m) });

            // Act
            var result = await controller.CreateReservaImpresora(reservaDTO);

            //Assert
            //we check that the response type is Created and obtain the reserva
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetReservaImpresora", createdResult.ActionName);
            var actualReservaDetailDTO = Assert.IsType<ReservaImpresoraDetailDTO>(createdResult.Value);

            //we check that the expected and actual are the same
            Assert.Equal(expectedReservaDetailDTO, actualReservaDetailDTO);
        }
    }
}