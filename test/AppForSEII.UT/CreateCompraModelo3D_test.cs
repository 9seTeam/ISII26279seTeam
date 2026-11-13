using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.CompraModelo3DController_test
{
    public class CreateCompraModelo3D_test : AppForSEII4SqliteUT
    {
        private const string _correo = "elena@uclm.es";
        private const string _nombre = "Elena";
        private const string _apellidos = "Navarro Martínez";
        private const string _direccion = "Calle Mayor 3, Albacete";
        private const string _descripcion = "Modelos para imprimir";

        private const string _modelo1Nombre = "Dragon articulado";
        private const string _modelo2Nombre = "Torre de Pisa figura";
        private const string _modelo3Nombre = "Modelo antiguo";

        public CreateCompraModelo3D_test()
        {
            var licenciaVigente = new LicenciaModelo3D("Uso personal", DateTime.Now.AddYears(1));
            //this licencia has already expired so its modelo cannot be bought
            var licenciaCaducada = new LicenciaModelo3D("Licencia caducada", DateTime.Now.AddDays(-1));

            var modelos = new List<Modelo3D>() {
                new Modelo3D(_modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, licenciaVigente),
                new Modelo3D(_modelo2Nombre, "Decoracion", FormatoModelo3D.OBJ, 4.50m, licenciaVigente),
                new Modelo3D(_modelo3Nombre, "Miniaturas", FormatoModelo3D.TresMF, 14.90m, licenciaCaducada),
            };

            Cliente cliente = new Cliente("1", "Elena", "Navarro Martínez", _correo, _direccion);

            _context.Clientes.Add(cliente);
            //the licencias are saved too because they are related to the modelos
            _context.AddRange(modelos);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_CreateCompraModelo3D()
        {
            var compraSinItems = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>());

            var compraItemRepetido = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(1, _modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, 1),
                    new CompraModelo3DItemDTO(1, _modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, 2) });

            var compraCorreoNoRegistrado = new CompraModelo3DCreateDTO(_nombre, _apellidos, "victor.lopez@uclm.es", _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(1, _modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, 1) });

            var compraModeloNoExiste = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(99, "Modelo inexistente", "Miniaturas", FormatoModelo3D.STL, 1.00m, 1) });

            var compraLicenciasCero = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(1, _modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, 0) });

            var compraLicenciaCaducada = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(3, _modelo3Nombre, "Miniaturas", FormatoModelo3D.TresMF, 14.90m, 1) });

            var compraNombreClienteInvalido = new CompraModelo3DCreateDTO("Cliente", _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(3, _modelo3Nombre, "Miniaturas", FormatoModelo3D.TresMF, 14.90m, 1) });

            var allTests = new List<object[]>
            {             //input for CreateCompraModelo3D - Error expected
                new object[] { compraSinItems, "Error! You must include at least one modelo 3D to be bought" },
                new object[] { compraItemRepetido, "Error! A modelo 3D cannot appear more than once" },
                new object[] { compraCorreoNoRegistrado, "Error! The email is not registered" },
                new object[] { compraModeloNoExiste, "Error! Modelo 3D with id 99 does not exist" },
                new object[] { compraLicenciasCero, "Error! The number of licenses of 'Dragon articulado' must be at least 1" },
                new object[] { compraLicenciaCaducada, "Error! The license of 'Modelo antiguo' has expired" },
                new object[] { compraNombreClienteInvalido, "¡Error! Cliente no es un nombre válido" },
            };

            return allTests;
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateCompraModelo3D))]
        public async Task CreateCompraModelo3D_Error_test(CompraModelo3DCreateDTO compraDTO, string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<CompraModelo3DController>>();
            ILogger<CompraModelo3DController> logger = mock.Object;
            var controller = new CompraModelo3DController(_context, logger);

            // Act
            var result = await controller.CreateCompraModelo3D(compraDTO);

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
        public async Task CreateCompraModelo3D_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraModelo3DController>>();
            ILogger<CompraModelo3DController> logger = mock.Object;
            var controller = new CompraModelo3DController(_context, logger);

            //the client only sends the id and the number of licenses of each modelo, the rest is replaced by the database data
            var compraDTO = new CompraModelo3DCreateDTO(_nombre, _apellidos, _correo, _direccion,
                _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(1, "string", "string", FormatoModelo3D.STL, 0m, 3),
                    new CompraModelo3DItemDTO(2, "string", "string", FormatoModelo3D.STL, 0m, 1) });

            var expectedCompraDetailDTO = new CompraModelo3DDetailDTO(1, DateTime.Now, _nombre, _apellidos,
                _correo, _direccion, _descripcion, MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>() {
                    new CompraModelo3DItemDTO(1, _modelo1Nombre, "Miniaturas", FormatoModelo3D.STL, 9.99m, 3),
                    new CompraModelo3DItemDTO(2, _modelo2Nombre, "Decoracion", FormatoModelo3D.OBJ, 4.50m, 1) });

            // Act
            var result = await controller.CreateCompraModelo3D(compraDTO);

            //Assert
            //we check that the response type is Created and obtain the compra
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetCompraModelo3D", createdResult.ActionName);
            var actualCompraDetailDTO = Assert.IsType<CompraModelo3DDetailDTO>(createdResult.Value);

            //we check that the expected and actual are the same
            Assert.Equal(expectedCompraDetailDTO, actualCompraDetailDTO);
        }
    }
}