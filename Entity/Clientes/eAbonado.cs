using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class eAbonado : eParameter
    {
        public int Id { get; set; }

        public string NombreCompleto { get; set; }

        public string Direccion { get; set; }

        public string Telefono { get; set; }

        public string Identidad { get; set; }

        public string Codigo { get; set; }

        public DateTime FechaRegistro { get; set; }

        public int EstadoAbonadoId { get; set; }

        public bool Activo { get; set; }
    }
}
