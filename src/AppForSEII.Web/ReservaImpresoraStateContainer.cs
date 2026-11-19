using AppForSEII.Web.API;

namespace AppForSEII2526.Web {
    public class ReservaImpresoraStateContainer {

        //we create an instance of Reserva when an instance of ReservaImpresoraStateContainer is created
        public ReservaImpresorasCreateDTO Reserva { get; private set; } = new ReservaImpresorasCreateDTO() {
            Items = new List<ReservaImpresoraItemDTO>()
        };

        //we compute the TotalPrice of the impresoras we have selected
        public decimal TotalPrice {
            get {
                return Reserva.Items.Sum(i => SubtotalOf(i));
            }
        }

        public event Action? OnChange;

        private void NotifyStateChanged() => OnChange?.Invoke();

        //orden de TipoImpresora en el API: el valor numérico del enum es su posición
        private static readonly string[] _tipos = { "Filamento", "Resina", "Polimero" };

        public void AddImpresoraToReserva(ImpresoraParaReservarDTO impresora) {
            //before adding an impresora we checked whether it has been already added
            if (!Reserva.Items.Any(i => i.ImpresoraId == impresora.Id))
                //we add it if it is not in the list, reserved for one hour by default
                Reserva.Items.Add(new ReservaImpresoraItemDTO() {
                    ImpresoraId = impresora.Id,
                    Nombre = impresora.Nombre,
                    Modelo = impresora.Modelo,
                    Tipo = (TipoImpresora)Array.IndexOf(_tipos, impresora.Tipo),
                    Descripcion = impresora.Descripcion,
                    TiempoReserva = (TiempoReserva)0,   //UnaHora
                    PrecioKilovatioHora = impresora.PrecioKwh,
                    PrecioReserva = impresora.PrecioReserva,
                    PrecioSubtotal = impresora.PrecioReserva,
                }
            );
        }

        //subtotal of one impresora: precio de reserva x horas (the same formula the API uses when it saves the reserva)
        public decimal SubtotalOf(ReservaImpresoraItemDTO item) {
            return Convert.ToDecimal(HorasDeReserva(item.TiempoReserva) * item.PrecioReserva);
        }

        //horas de cada TiempoReserva: el valor numérico del enum es su posición en el API
        public static int HorasDeReserva(TiempoReserva tiempo) {
            return (int)tiempo switch {
                0 => 1,    //UnaHora
                1 => 2,    //DosHoras
                2 => 3,    //TresHoras
                3 => 4,    //CuatroHoras
                4 => 5,    //CincoHoras
                5 => 24,   //UnDia
                6 => 48,   //DosDias
                _ => 1
            };
        }

        //to delete impresoras from the list of selected impresoras
        public void RemoveReservaItem(ReservaImpresoraItemDTO item) {
            Reserva.Items.Remove(item);
        }

        //we eliminate all the impresoras from the list
        public void ClearReservaCart() {
            Reserva.Items.Clear();
        }

        //we have already finished the process of reserving, thus, we create a new Reserva
        public void ReservaProcessed() {
            Reserva = new ReservaImpresorasCreateDTO() {
                Items = new List<ReservaImpresoraItemDTO>()
            };
        }
    }
}