using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.ReservaImpresoraDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.ReservaImpresoraController_test
{
    public class GetReservaImpresora_test : AppForSEII4SqliteUT
    {
        public GetReservaImpresora_test()
        {
            var impresoras = new List<Impresora3D>() {
                new Impresora3D("HP", "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", 0.25m, 5.00m),
                new Impresora3D("Lenovo", "Lenovo X", TipoImpresora.Resina, "Impresora de resina", 0.30m, 7.50m),
            };

            ApplicationUser user = new ApplicationUser("1", "Elena", "Navarro Martínez", "elena@uclm.es");

            var reserva = new ReservaImpresora(DateTime.Now, "Elena", "Navarro Martínez",
                "Calle Mayor 3, Albacete", 0m, MetodoPago.TarjetaCredito);
            reserva.ClienteId = user.Id;
            // el subtotal de cada línea es precio de reserva x horas
            reserva.Lineas.Add(new LineaReserva(TiempoReserva.UnaHora, 1 * impresoras[0].PrecioReserva) {
                Impresora = impresoras[0]
            });
            reserva.Lineas.Add(new LineaReserva(TiempoReserva.DosHoras, 2 * impresoras[1].PrecioReserva) {
                Impresora = impresoras[1]
            });
            reserva.PrecioTotal = reserva.Lineas.Sum(l => l.PrecioSubtotal);

            _context.ApplicationUsers.Add(user);
            _context.AddRange(impresoras);
            _context.Add(reserva);
            _context.SaveChanges();
        }

        [Fact]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetReservaImpresora_NotFound_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaImpresorasController>>();
            ILogger<ReservaImpresorasController> logger = mock.Object;
            var controller = new ReservaImpresorasController(_context, logger);

            // Act
            var result = await controller.GetReservaImpresora(0);

            //Assert
            //we check that the response type is NotFound
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        [Trait("Database", "WithoutFixture")]
        public async Task GetReservaImpresora_Found_test()
        {
            // Arrange
            var mock = new Mock<ILogger<ReservaImpresorasController>>();
            ILogger<ReservaImpresorasController> logger = mock.Object;
            var controller = new ReservaImpresorasController(_context, logger);

            var expectedReserva = new ReservaImpresoraDetailDTO(1, DateTime.Now, "elena@uclm.es",
                "Elena", "Navarro Martínez", "Calle Mayor 3, Albacete",
                MetodoPago.TarjetaCredito, new List<ReservaImpresoraItemDTO>());
            expectedReserva.Items.Add(new ReservaImpresoraItemDTO(1, "HP", "HP V2", TipoImpresora.Filamento,
                "Impresora de sobremesa", TiempoReserva.UnaHora, 0.25m, 5.00m, 5.00m));
            expectedReserva.Items.Add(new ReservaImpresoraItemDTO(2, "Lenovo", "Lenovo X", TipoImpresora.Resina,
                "Impresora de resina", TiempoReserva.DosHoras, 0.30m, 7.50m, 15.00m));

            // Act
            var result = await controller.GetReservaImpresora(1);

            //Assert
            //we check that the response type is OK and obtain the reserva
            var okResult = Assert.IsType<OkObjectResult>(result);
            var reservaDTOActual = Assert.IsType<ReservaImpresoraDetailDTO>(okResult.Value);
            //we check that the expected and actual are the same
            Assert.Equal(expectedReserva, reservaDTOActual);
        }
    }
}