using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatGPT_University
{
    public class Conexion
    {
        public SqlConnection Get_Conexion()
        {
			SqlConnection cn = new SqlConnection("Server=CARLOS-PC\\SQLEXPRESS;Database=ChatGPT_Uni_DB;TrustServerCertificate=True;User Id=sa;Password=123456;");
			return cn;
		}
		public string Get_Conexion_String()
		{
			string connection = "Server=CARLOS-PC\\SQLEXPRESS;Database=ChatGPT_Uni_DB;TrustServerCertificate=True;User Id=sa;Password=123456;";

			return connection;
		}
	}
}
