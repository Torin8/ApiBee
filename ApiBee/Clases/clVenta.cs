using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiBee.Clases
{
    internal class clVenta
    {
        private List<VentaRenglon> renglonesVenta = new List<VentaRenglon>();

        public class VentaRenglon
        {
            public int IdRenglon { get; set; }
            public string Producto { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
            public decimal Importe { get; set; }
        }

    }
}
