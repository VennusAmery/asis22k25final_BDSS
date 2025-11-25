using System;
using System.Data.Odbc;

namespace Capa_Modelo_MB
{
    public class Cls_Conexion
    {
        private const string DSN = "Bd_Hoteleria"; 

        public OdbcConnection fun_conexion_bd()
        {

            string connStr = $"DSN={DSN};";

            var cn = new OdbcConnection(connStr);

            try
            {
                cn.Open();
            }
            catch (OdbcException ex)
            {
                throw new Exception("Error al conectar con el DSN '" + DSN + "': " + ex.Message);
            }

            return cn;
        }

        public void pro_desconexion(OdbcConnection cn)
        {
            if (cn == null)
                return;

            try
            {
                if (cn.State != System.Data.ConnectionState.Closed)
                    cn.Close();
            }
            catch (OdbcException ex)
            {
                Console.WriteLine("Error al cerrar la conexión: " + ex.Message);
            }
        }
    }
}
