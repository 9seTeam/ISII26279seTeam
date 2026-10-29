using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.CompraModelo3DController_test
{
    public class GetCompraModelo3D_test : AppForSEII4SqliteUT
    {
        public GetCompraModelo3D_test()
        {
            var licencia = new LicenciaModelo3D("Uso personal", DateTime.Now.AddYears(1));

            var modelos = new List<Modelo3D>() {
                new Modelo3D("Dragon articulado", "Miniaturas", FormatoModelo3D.STL, 9.99m, licencia),
                new Modelo3D("Torre de Pisa figura", "Decoracion", FormatoModelo3D.OBJ, 4.50m, licencia),
            };

            ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");

            var compra = new CompraModelo3D("Elena", "Navarro Martínez", "elena@uclm.es",
                "Calle Mayor 3, Albacete", "Modelos para imprimir en casa", MetodoPago.TarjetaCredito);
            compra.ClienteId = user.Id;
            compra.Lineas.Add(new LineaCompraModelo(2, modelos[0].Precio, 2 * modelos[0].Precio) {
                Modelo3D = modelos[0]
            });
            compra.Lineas.Add(new LineaCompraModelo(1, modelos[1].Precio, 1 * modelos[1].Precio) {
                Modelo3D = modelos[1]
            });
            compra.PrecioTotal = compra.Lineas.Sum(l => l.Subtotal);

            _context.ApplicationUsers.Add(user);
            //the licencia is saved too because it is related to the modelos
            _context.AddRange(modelos);
            _context.Add(compra);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetCompraModelo3D_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraModelo3DController>>();
            ILogger<CompraModelo3DController> logger = mock.Object;
            var controller = new CompraModelo3DController(_context, logger);

            // Act
            var result = await controller.GetCompraModelo3D(0);

            //Assert
            //we check that the response type is NotFound
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetCompraModelo3D_Found_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraModelo3DController>>();
            ILogger<CompraModelo3DController> logger = mock.Object;
            var controller = new CompraModelo3DController(_context, logger);

            var expectedCompra = new CompraModelo3DDetailDTO(1, DateTime.Now, "Elena", "Navarro Martínez",
                "elena@uclm.es", "Calle Mayor 3, Albacete", "Modelos para imprimir en casa",
                MetodoPago.TarjetaCredito, new List<CompraModelo3DItemDTO>());
            expectedCompra.Items.Add(new CompraModelo3DItemDTO(1, "Dragon articulado", "Miniaturas", FormatoModelo3D.STL, 9.99m, 2));
            expectedCompra.Items.Add(new CompraModelo3DItemDTO(2, "Torre de Pisa figura", "Decoracion", FormatoModelo3D.OBJ, 4.50m, 1));

            // Act
            var result = await controller.GetCompraModelo3D(1);

            //Assert
            //we check that the response type is OK and obtain the compra
            var okResult = Assert.IsType<OkObjectResult>(result);
            var compraDTOActual = Assert.IsType<CompraModelo3DDetailDTO>(okResult.Value);
            //we check that the expected and actual are the same
            Assert.Equal(expectedCompra, compraDTOActual);
        }
    }
}