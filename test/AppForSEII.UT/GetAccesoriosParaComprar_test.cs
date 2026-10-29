using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.AccesoriosController_test
{
    public class GetAccesoriosParaComprar_test : AppForSEII4SqliteUT
    {
        public GetAccesoriosParaComprar_test()
        {
            var accesorios = new List<Accesorio>() {
                new Accesorio("Boquilla pfa", CategoriaAccesorio.Boquillas, "Resina", 20, 8.50m),
                new Accesorio("Allen", CategoriaAccesorio.Herramientas, "Universal", 10, 25.00m),
                new Accesorio("LimpiaFull", CategoriaAccesorio.KitsLimpieza, "Universal", 15, 18.00m),
                //this accesorio has cantidadDisponible=0 so it shouldn't be returned when
                //quering for accesorios for being purchased
                new Accesorio("Base PEI", CategoriaAccesorio.BasesImpresion, "Ender3", 0, 12.00m),
            };

            _context.AddRange(accesorios);
            _context.SaveChanges();
        }


        public static IEnumerable<object?[]> TestCasesFor_GetAccesoriosParaComprar_OK()
        {

            var accesorioDTOs = new List<AccesorioParaComprarDTO>() {
                new AccesorioParaComprarDTO(1, "Boquilla pfa", "Boquillas", "Resina", 20, 8.50m),
                new AccesorioParaComprarDTO(2, "Allen", "Herramientas", "Universal", 10, 25.00m),
                new AccesorioParaComprarDTO(3, "LimpiaFull", "KitsLimpieza", "Universal", 15, 18.00m),
            };

            var accesorioDTOsTC1 = new List<AccesorioParaComprarDTO>() { accesorioDTOs[0], accesorioDTOs[1], accesorioDTOs[2] }
                    //the GetAccesoriosParaComprar method returns the accesorios ordered by nombre
                    .OrderBy(a => a.Nombre).ToList();

            var accesorioDTOsTC2 = new List<AccesorioParaComprarDTO>() { accesorioDTOs[0] };
            var accesorioDTOsTC3 = new List<AccesorioParaComprarDTO>() { accesorioDTOs[1] };
            var accesorioDTOsTC4 = new List<AccesorioParaComprarDTO>() { accesorioDTOs[2] };
            var accesorioDTOsEmpty = new List<AccesorioParaComprarDTO>();

            var allTests = new List<object?[]>
            {             //filters to apply - expected accesorios
                new object?[] { null, null, accesorioDTOsTC1 },
                new object?[] { "Boquilla", null, accesorioDTOsTC2 },
                new object?[] { null, CategoriaAccesorio.Herramientas, accesorioDTOsTC3 },
                new object?[] { "Limpia", CategoriaAccesorio.KitsLimpieza, accesorioDTOsTC4 },
                //the only accesorio of this category has no stock, so nothing is returned
                new object?[] { null, CategoriaAccesorio.BasesImpresion, accesorioDTOsEmpty },
                //no accesorio contains this name
                new object?[] { "zzz", null, accesorioDTOsEmpty },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetAccesoriosParaComprar_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetAccesoriosParaComprar_OK_test(string? filterNombre, CategoriaAccesorio? filterCategoria,
            IList<AccesorioParaComprarDTO> expectedAccesorios)
        {
            // Arrange
            var mock = new Mock<ILogger<AccesoriosController>>();
            ILogger<AccesoriosController> logger = mock.Object;
            var controller = new AccesoriosController(_context, logger);

            // Act
            var result = await controller.GetAccesoriosParaComprar(filterNombre, filterCategoria);

            //Assert
            //we check that the response type is OK
            var okResult = Assert.IsType<OkObjectResult>(result);
            //and obtain the list of accesorios
            var accesorioDTOsActual = Assert.IsType<List<AccesorioParaComprarDTO>>(okResult.Value);
            Assert.Equal(expectedAccesorios, accesorioDTOsActual);
        }

    }
}