using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.CompraAccesoriosController_test
{
    public class GetCompraAccesorios_test : AppForSEII4SqliteUT
    {
        public GetCompraAccesorios_test()
        {
            var accesorios = new List<Accesorio>() {
                new Accesorio("Boquilla pfa", CategoriaAccesorio.Boquillas, "Resina", 20, 8.50m),
                new Accesorio("LimpiaFull", CategoriaAccesorio.KitsLimpieza, "Universal", 15, 18.00m),
            };

            ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");

            var compra = new CompraAccesorios("Elena", "Navarro Martínez", "Calle Mayor 3, Albacete",
                "600123456", MetodoPago.TarjetaCredito);
            compra.ClienteId = user.Id;
            compra.Lineas.Add(new LineaCompraAccesorio(2, accesorios[0].Precio, 2 * accesorios[0].Precio) {
                Accesorio = accesorios[0]
            });
            compra.Lineas.Add(new LineaCompraAccesorio(1, accesorios[1].Precio, 1 * accesorios[1].Precio) {
                Accesorio = accesorios[1]
            });
            compra.PrecioTotal = compra.Lineas.Sum(l => l.Subtotal);

            _context.ApplicationUsers.Add(user);
            _context.AddRange(accesorios);
            _context.Add(compra);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetCompraAccesorios_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraAccesoriosController>>();
            ILogger<CompraAccesoriosController> logger = mock.Object;
            var controller = new CompraAccesoriosController(_context, logger);

            // Act
            var result = await controller.GetCompraAccesorios(0);

            //Assert
            //we check that the response type is NotFound
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetCompraAccesorios_Found_test()
        {
            // Arrange
            var mock = new Mock<ILogger<CompraAccesoriosController>>();
            ILogger<CompraAccesoriosController> logger = mock.Object;
            var controller = new CompraAccesoriosController(_context, logger);

            var expectedCompra = new CompraAccesoriosDetailDTO(1, DateTime.Now, "elena@uclm.es",
                "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete", "600123456",
                MetodoPago.TarjetaCredito, new List<CompraAccesoriosItemDTO>());
            expectedCompra.Items.Add(new CompraAccesoriosItemDTO(1, "Boquilla pfa", CategoriaAccesorio.Boquillas, "Resina", 2, 8.50m));
            expectedCompra.Items.Add(new CompraAccesoriosItemDTO(2, "LimpiaFull", CategoriaAccesorio.KitsLimpieza, "Universal", 1, 18.00m));

            // Act
            var result = await controller.GetCompraAccesorios(1);

            //Assert
            //we check that the response type is OK and obtain the compra
            var okResult = Assert.IsType<OkObjectResult>(result);
            var compraDTOActual = Assert.IsType<CompraAccesoriosDetailDTO>(okResult.Value);
            //we check that the expected and actual are the same
            Assert.Equal(expectedCompra, compraDTOActual);
        }
    }
}