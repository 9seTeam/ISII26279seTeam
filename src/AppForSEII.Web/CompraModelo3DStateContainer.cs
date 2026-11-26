using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class CompraModelo3DStateContainer {

        //we create an instance of CompraModelo3D when an instance of CompraModelo3DStateContainer is created
        public CompraModelo3DCreateDTO Compra { get; private set; } = new CompraModelo3DCreateDTO() {
            Items = new List<CompraModelo3DItemDTO>()
        };

        //we compute the TotalPrice of the modelos we have selected
        public decimal TotalPrice {
            get {
                return Convert.ToDecimal(Compra.Items.Sum(i => i.CantidadLicencias * i.PrecioUnidad));
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        //orden de FormatoModelo3D en el API: el valor numérico del enum es su posición
        private static readonly string[] _formatos = { "STL", "OBJ", "TresMF" };

        public void AddModeloToCompra(ModeloParaComprarDTO modelo) {
            //before adding a modelo we checked whether it has been already added
            if (!Compra.Items.Any(i => i.ModeloId == modelo.Id))
                //we add it if it is not in the list, with one license by default
                Compra.Items.Add(new CompraModelo3DItemDTO() {
                    ModeloId = modelo.Id,
                    Nombre = modelo.Nombre,
                    Categoria = modelo.Categoria,
                    Formato = (FormatoModelo3D)Array.IndexOf(_formatos, modelo.Formato),
                    PrecioUnidad = modelo.Precio,
                    CantidadLicencias = 1,
                }
            );
        }

        //to delete modelos from the list of selected modelos
        public void RemoveCompraItem(CompraModelo3DItemDTO item) {
            Compra.Items.Remove(item);
        }

        //we eliminate all the modelos from the list
        public void ClearCompraCart() {
            Compra.Items.Clear();
        }

        //we have already finished the process of buying, thus, we create a new Compra
        public void CompraProcessed() {
            Compra = new CompraModelo3DCreateDTO() {
                Items = new List<CompraModelo3DItemDTO>()
            };
        }
    }
}