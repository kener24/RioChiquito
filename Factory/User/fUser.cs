using DAO;
using Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Factory
{
    public class fUser
    {
        DbContextG2 db { get; set; }

        public fUser()
        {
            db = new DbContextG2();
        }

        public List<eUser> toList(string text)
        {
            List<eUser> list = db.User
                                 .Where(j => j.Name.Contains(text)
                                          || j.UserName.Contains(text)
                                          || j.Email.Contains(text))
                                 .ToList();
            return list;
        }

        public int getId()
        {
            int Id = 1;
            eUser entity = db.User.OrderByDescending(j => j.Id).FirstOrDefault();

            if (entity != null)
            {
                Id = entity.Id + 1;
            }
            return Id;
        }

        public eUser getForId(int? Id)
        {
            eUser entity = db.User
                             .Where(j => j.Id == Id)
                             .FirstOrDefault();

            if (entity == null)
            {
                entity = new eUser()
                {
                    Id = this.getId()
                };
            }

            return entity;
        }

        public eUser forUserName(string UserName)
        {
            eUser entity;
            entity = db.User.Include(j=>j.UserCategory).FirstOrDefault(j => j.UserName == UserName);

            if(entity == null)
            {
                entity = new eUser { found = false, message = "Usuario no encontrado" };
            }

            return entity;
        }
        public int save(eUser entity)
        {
            int success = 1;

            try
            {
                db.User.AddOrUpdate(entity);
                db.SaveChanges();
            }
            catch (Exception)
            {
                success = 0;
            }

            return success;
        }

        public string[] Remove(int id)
        {
            string message = "";
            bool success = false;

            try
            {
                var getData = db.User.FirstOrDefault(j => j.Id == id);

                if (getData == null)
                {
                    message = "Usuario no existe";
                    success = false;
                }
                else
                {
                    db.User.Remove(getData);
                    db.SaveChanges();
                    message = "Usuario eliminado";
                    success = true;
                }
            }
            catch (Exception ex)
            {
                message = "Error al eliminar usuario " + ex.Message.ToString();
                success = false;
            }

            return new string[] { message, success.ToString() };
        }
    }
}
