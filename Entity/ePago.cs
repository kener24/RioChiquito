using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class ePago : eParameter
    {
        public int Id { get; set; }

        public int AbonadoId { get; set; }

        public int TarifaId { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        public int Mes { get; set; }

        public int Año { get; set; }

        public bool Activo { get; set; }
    }
}
