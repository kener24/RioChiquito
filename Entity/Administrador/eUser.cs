using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    [Table("User")]
    public class eUser:eParameter
    {
        [Key,
            DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required,
            StringLength(60),
            Display(Name = "Nombre de Usuario")]
        public string UserName { get; set; }
        [Required,
            StringLength(60),
            Display(Name = "Clave")]
        public string Password { get; set; }
        [Required,
            StringLength(60),
            Display(Name = "Nombre completo")]
        public string Name { get; set; }
        [Required,
            StringLength(60),
            Display(Name = "Telefono")]
        public string Phone { get; set; }
        [Required,
            StringLength(60),
            Display(Name = "Correo")]
        public string Email { get; set; }
        [Required,
            Display(Name = "Categoria")]
        public int UserCategoryId { get; set; }

        [ForeignKey("UserCategoryId")]
        public eUserCategory UserCategory { get; set; }

            
        public bool Administrador { get; set; }

    }

    public class eLogin
    {
        [Required, Display(Name = "Nombre de usuario")]
        public string UserName { get; set; }
        [Required, Display(Name = "Clave")]
        public string Password { get; set; }
        public string toURL { get; set; }
    }

}
