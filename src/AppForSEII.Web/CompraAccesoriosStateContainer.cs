using AppForSEII.Web.API;

namespace AppForSEII.Web {
    public class CompraAccesoriosStateContainer {

        //we create an instance of CompraAccesorios when an instance of CompraAccesoriosStateContainer is created
        public CompraAccesoriosCreateDTO Compra { get; private set; } = new CompraAccesoriosCreateDTO() {
            Items = new List<CompraAccesoriosItemDTO>()
        };

        //we compute the TotalPrice of the accesorios we have selected
        public decimal TotalPrice {
            get {
                return Convert.ToDecimal(Compra.Items.Sum(i => i.Cantidad * i.PrecioUnidad));
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        //orden de CategoriaAccesorio en el API: el valor numérico del enum es su posición
        private static readonly string[] _categorias = { "Boquillas", "BasesImpresion", "Herramientas", "KitsLimpieza", "Repuestos" };

        public void AddAccesorioToCompra(AccesorioParaComprarDTO accesorio) {
            //before adding an accesorio we checked whether it has been already added
            if (!Compra.Items.Any(i => i.AccesorioId == accesorio.Id))
                //we add it if it is not in the list, with one unit by default
                Compra.Items.Add(new CompraAccesoriosItemDTO() {
                    AccesorioId = accesorio.Id,
                    Nombre = accesorio.Nombre,
                    Categoria = (CategoriaAccesorio)Array.IndexOf(_categorias, accesorio.Categoria),
                    Compatibilidad = accesorio.Compatibilidad,
                    Cantidad = 1,
                    PrecioUnidad = accesorio.Precio,
                }
            );
        }

        //to delete accesorios from the list of selected accesorios
        public void RemoveCompraItem(CompraAccesoriosItemDTO item) {
            Compra.Items.Remove(item);
        }

        //we eliminate all the accesorios from the list
        public void ClearCompraCart() {
            Compra.Items.Clear();
        }

        //we have already finished the process of buying, thus, we create a new Compra
        public void CompraProcessed() {
            Compra = new CompraAccesoriosCreateDTO() {
                Items = new List<CompraAccesoriosItemDTO>()
            };
        }
    }
}