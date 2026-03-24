using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class eTarifa : eParameter
    {
        public int Id { get; set; }

        public string Descripcion { get; set; }

        public decimal Monto { get; set; }

        public bool Activo { get; set; }
    }
}
