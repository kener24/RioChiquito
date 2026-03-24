using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class eParameter
    {
        [NotMapped]
        public bool found { get; set; }
        [NotMapped]
        public string message { get; set; }
    }
}
