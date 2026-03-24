using Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{

    public class DbContextG2 : DbContext
    {
        public static SqlConnection conn = new SqlConnection(@"server=REDES-KP; uid=sa; pwd=2536; database=JuntaG2;");
        public DbContextG2() : base(conn.ConnectionString)
        {

        }

        public DbSet<eUserCategory> UserCategory { get; set; }
        public DbSet<eUser> User { get; set; }

    }
}
