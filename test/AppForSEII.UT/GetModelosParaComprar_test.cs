using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppForSEII.UT.ModelosController_test
{
    public class GetModelosParaComprar_test : AppForSEII4SqliteUT
    {
        public GetModelosParaComprar_test()
        {
            var licenciaPersonal = new LicenciaModelo3D("Uso personal", DateTime.Now.AddYears(1));
            var licenciaTemporal = new LicenciaModelo3D("Licencia temporal", DateTime.Now.AddDays(20));

            var modelos = new List<Modelo3D>() {
                new Modelo3D("Dragon articulado", "Miniaturas", FormatoModelo3D.STL, 9.99m, licenciaPersonal),
                new Modelo3D("Torre de Pisa figura", "Decoracion", FormatoModelo3D.OBJ, 4.50m, licenciaPersonal),
                new Modelo3D("Pack figuras ajedrez", "Miniaturas", FormatoModelo3D.TresMF, 14.90m, licenciaTemporal),
            };

            //the licencias are saved too because they are related to the modelos
            _context.AddRange(modelos);
            _context.SaveChanges();
        }


        public static IEnumerable<object?[]> TestCasesFor_GetModelosParaComprar_OK()
        {

            var modeloDTOs = new List<ModeloParaComprarDTO>() {
                new ModeloParaComprarDTO(1, "Dragon articulado", "Miniaturas", "Uso personal", "STL", 9.99m),
                new ModeloParaComprarDTO(2, "Torre de Pisa figura", "Decoracion", "Uso personal", "OBJ", 4.50m),
                new ModeloParaComprarDTO(3, "Pack figuras ajedrez", "Miniaturas", "Licencia temporal", "TresMF", 14.90m),
            };

            var modeloDTOsTC1 = new List<ModeloParaComprarDTO>() { modeloDTOs[0], modeloDTOs[1], modeloDTOs[2] }
                    //the GetModelosParaComprar method returns the modelos ordered by nombre
                    .OrderBy(m => m.Nombre).ToList();

            var modeloDTOsTC2 = new List<ModeloParaComprarDTO>() { modeloDTOs[0] };

            var modeloDTOsTC3 = new List<ModeloParaComprarDTO>() { modeloDTOs[0], modeloDTOs[2] }
                    .OrderBy(m => m.Nombre).ToList();

            var modeloDTOsTC4 = new List<ModeloParaComprarDTO>() { modeloDTOs[1] };
            var modeloDTOsEmpty = new List<ModeloParaComprarDTO>();

            var allTests = new List<object?[]>
            {             //filters to apply - expected modelos
                new object?[] { null, null, modeloDTOsTC1 },
                new object?[] { "Dragon", null, modeloDTOsTC2 },
                new object?[] { null, "Miniaturas", modeloDTOsTC3 },
                new object?[] { "Pisa", "Decoracion", modeloDTOsTC4 },
                //the name matches a modelo of Miniaturas, but the category does not, so nothing is returned
                new object?[] { "Dragon", "Decoracion", modeloDTOsEmpty },
                //no modelo contains this name
                new object?[] { "zzz", null, modeloDTOsEmpty },
            };

            return allTests;
        }

        [Theory]
        [MemberData(nameof(TestCasesFor_GetModelosParaComprar_OK))]
        [Trait("Database", "WithoutFixture")]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetModelosParaComprar_OK_test(string? filterNombre, string? filterCategoria,
            IList<ModeloParaComprarDTO> expectedModelos)
        {
            // Arrange
            var mock = new Mock<ILogger<ModelosController>>();
            ILogger<ModelosController> logger = mock.Object;
            var controller = new ModelosController(_context, logger);

            // Act
            var result = await controller.GetModelosParaComprar(filterNombre, filterCategoria);

            //Assert
            //we check that the response type is OK
            var okResult = Assert.IsType<OkObjectResult>(result);
            //and obtain the list of modelos
            var modeloDTOsActual = Assert.IsType<List<ModeloParaComprarDTO>>(okResult.Value);
            Assert.Equal(expectedModelos, modeloDTOsActual);
        }

    }
}