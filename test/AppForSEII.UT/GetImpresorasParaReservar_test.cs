using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.ReservarController_test
{
    public class GetImpresorasParaReservar_test : AppForSEII4SqliteUT
    {
        public GetImpresorasParaReservar_test()
        {
            var impresoras = new List<Impresora3D>() {
                new Impresora3D("HP", "HP V2", TipoImpresora.Filamento, "Impresora de sobremesa", 0.25m, 5.00m),
                new Impresora3D("Lenovo", "Lenovo X", TipoImpresora.Resina, "Impresora de resina", 0.30m, 7.50m),
                new Impresora3D("Prink", "Prink MK4", TipoImpresora.Polimero, "Impresora de gama alta", 0.35m, 9.00m),
            };

            _context.AddRange(impresoras);
            _context.SaveChanges();
        }


        public static IEnumerable<object?[]> TestCasesFor_GetImpresorasParaReservar_OK()
        {

            var impresoraDTOs = new List<ImpresoraParaReservarDTO>() {
                new ImpresoraParaReservarDTO(1, "HP", "HP V2", "Filamento", "Impresora de sobremesa", 0.25m, 5.00m),
                new ImpresoraParaReservarDTO(2, "Lenovo", "Lenovo X", "Resina", "Impresora de resina", 0.30m, 7.50m),
                new ImpresoraParaReservarDTO(3, "Prink", "Prink MK4", "Polimero", "Impresora de gama alta", 0.35m, 9.00m),
            };

            var impresoraDTOsTC1 = new List<ImpresoraParaReservarDTO>() { impresoraDTOs[0], impresoraDTOs[1], impresoraDTOs[2] }
                    //the GetImpresorasParaReservar method returns the impresoras ordered by nombre
                    .OrderBy(i => i.Nombre).ToList();

            var impresoraDTOsTC2 = new List<ImpresoraParaReservarDTO>() { impresoraDTOs[1] };
            var impresoraDTOsTC3 = new List<ImpresoraParaReservarDTO>() { impresoraDTOs[0] };
            var impresoraDTOsTC4 = new List<ImpresoraParaReservarDTO>() { impresoraDTOs[2] };
            var impresoraDTOsEmpty = new List<ImpresoraParaReservarDTO>();

            var allTests = new List<object?[]>
            {             //filters to apply - expected impresoras
                new object?[] { null, null, impresoraDTOsTC1 },
                new object?[] { "Len", null, impresoraDTOsTC2 },
                new object?[] { null, TipoImpresora.Filamento, impresoraDTOsTC3 },
                new object?[] { "Pri", TipoImpresora.Polimero, impresoraDTOsTC4 },
                //the name matches HP, but HP is not of type Resina, so nothing is returned
                new object?[] { "HP", TipoImpresora.Resina, impresoraDTOsEmpty },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetImpresorasParaReservar_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetImpresorasParaReservar_OK_test(string? filterNombre, TipoImpresora? filterTipo,
            IList<ImpresoraParaReservarDTO> expectedImpresoras)
        {
            // Arrange
            var mock = new Mock<ILogger<ReservarController>>();
            ILogger<ReservarController> logger = mock.Object;
            var controller = new ReservarController(_context, logger);

            // Act
            var result = await controller.GetImpresorasParaReservar(filterNombre, filterTipo);

            //Assert
            //we check that the response type is OK
            var okResult = Assert.IsType<OkObjectResult>(result);
            //and obtain the list of impresoras
            var impresoraDTOsActual = Assert.IsType<List<ImpresoraParaReservarDTO>>(okResult.Value);
            Assert.Equal(expectedImpresoras, impresoraDTOsActual);
        }

    }
}