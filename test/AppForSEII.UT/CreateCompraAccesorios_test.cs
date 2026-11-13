using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.CompraAccesoriosController_test
{
    public class CreateCompraAccesorios_test : AppForSEII4SqliteUT
    {
        private const string _userName = "elena@uclm.es";
        private const string _nombre = "Elena";
        private const string _apellidos = "Navarro Martínez";
        private const string _direccion = "Calle Mayor 3, Albacete";
        private const string _telefono = "600123456";

        private const string _accesorio1Nombre = "Boquilla pfa";
        private const string _accesorio2Nombre = "LimpiaFull";
        private const string _accesorio3Nombre = "Base PEI";

        public CreateCompraAccesorios_test()
        {
            var accesorios = new List<Accesorio>() {
                new Accesorio(_accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 20, 8.50m),
                new Accesorio(_accesorio2Nombre, CategoriaAccesorio.KitsLimpieza, "Universal", 15, 18.00m),
                //this accesorio has cantidadDisponible=0 so it cannot be bought
                new Accesorio(_accesorio3Nombre, CategoriaAccesorio.BasesImpresion, "Ender3", 0, 12.00m),
            };

            Cliente cliente = new Cliente("1", "Elena", "Navarro Martínez", _userName, _direccion);

            _context.Clientes.Add(cliente);
            _context.AddRange(accesorios);
            _context.SaveChanges();
        }

        public static IEnumerable<object[]> TestCasesFor_CreateCompraAccesorios()
        {
            var compraSinItems = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>());

            var compraItemRepetido = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 1, 8.50m),
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 2, 8.50m) });

            var compraUsuarioNoRegistrado = new CompraAccesoriosCreateDTO("victor.lopez@uclm.es", _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 2, 8.50m) });

            var compraAccesorioNoExiste = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(99, "Accesorio inexistente", CategoriaAccesorio.Boquillas, "Resina", 1, 1.00m) });

            var compraCantidadCero = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 0, 8.50m) });

            var compraMasQueElStock = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 21, 8.50m) });

            var compraAccesorioSinStock = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(3, _accesorio3Nombre, CategoriaAccesorio.BasesImpresion, "Ender3", 1, 12.00m) });

            var direccionContieneApartado = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                "Apartado de Correos 123", _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(3, _accesorio3Nombre, CategoriaAccesorio.BasesImpresion, "Ender3", 1, 12.00m) });

            var allTests = new List<object[]>
            {             //input for CreateCompraAccesorios - Error expected
                new object[] { compraSinItems, "Error! You must include at least one accesorio to be bought" },
                new object[] { compraItemRepetido, "Error! An accesorio cannot appear more than once" },
                new object[] { compraUsuarioNoRegistrado, "Error! UserName is not registered" },
                new object[] { compraAccesorioNoExiste, "Error! Accesorio with id 99 does not exist" },
                new object[] { compraCantidadCero, "Error! The quantity of 'Boquilla pfa' must be at least 1" },
                new object[] { compraMasQueElStock, "Error! Only 20 units of 'Boquilla pfa' are available" },
                new object[] { compraAccesorioSinStock, "Error! Only 0 units of 'Base PEI' are available" },
                new object[] { direccionContieneApartado, "¡Error! No se realizan envíos a apartados de correos"},
            };

            return allTests;
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        [MemberData(nameof(TestCasesFor_CreateCompraAccesorios))]
        public async Task CreateCompraAccesorios_Error_test(CompraAccesoriosCreateDTO compraDTO, string errorExpected)
        {
            // Arrange
            var mock = new Mock<ILogger<CompraAccesoriosController>>();
            ILogger<CompraAccesoriosController> logger = mock.Object;
            var controller = new CompraAccesoriosController(_context, logger);

            // Act
            var result = await controller.CreateCompraAccesorios(compraDTO);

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
        public async Task CreateCompraAccesorios_Success_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraAccesoriosController>>();
            ILogger<CompraAccesoriosController> logger = mock.Object;
            var controller = new CompraAccesoriosController(_context, logger);

            //the client only sends the id and the quantity of each accesorio, the rest is replaced by the database data
            var compraDTO = new CompraAccesoriosCreateDTO(_userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, "string", CategoriaAccesorio.Boquillas, "string", 2, 0m),
                    new CompraAccesoriosItemDTO(2, "string", CategoriaAccesorio.Boquillas, "string", 1, 0m) });

            var expectedCompraDetailDTO = new CompraAccesoriosDetailDTO(1, DateTime.Now, _userName, _nombre, _apellidos,
                _direccion, _telefono, MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>() {
                    new CompraAccesoriosItemDTO(1, _accesorio1Nombre, CategoriaAccesorio.Boquillas, "Resina", 2, 8.50m),
                    new CompraAccesoriosItemDTO(2, _accesorio2Nombre, CategoriaAccesorio.KitsLimpieza, "Universal", 1, 18.00m) });

            // Act
            var result = await controller.CreateCompraAccesorios(compraDTO);

            //Assert
            //we check that the response type is Created and obtain the compra
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal("GetCompraAccesorios", createdResult.ActionName);
            var actualCompraDetailDTO = Assert.IsType<CompraAccesoriosDetailDTO>(createdResult.Value);

            //we check that the expected and actual are the same
            Assert.Equal(expectedCompraDetailDTO, actualCompraDetailDTO);

            //we check that the stock has been reduced in the database
            Assert.Equal(18, _context.Accesorios.Single(a => a.Nombre == _accesorio1Nombre).CantidadDisponible);
            Assert.Equal(14, _context.Accesorios.Single(a => a.Nombre == _accesorio2Nombre).CantidadDisponible);
        }
    }
}