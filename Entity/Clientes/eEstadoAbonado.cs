using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class eEstadoAbonado : eParameter
    {
        public int Id { get; set; }

        public string Descripcion { get; set; }

        public bool Activo { get; set; }
    }
}
