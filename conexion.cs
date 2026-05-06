using System.Data.SqlClient;

namespace GestionAnalisis_3196323
{
    class conexion
    {
        public string servidor, usuario, clave, db;
        public string cadena;

        public void conec()
        {
            servidor = @"CASTWINGS\SQLEXPRESS";
            db       = "DB_Analisis_3196323";
            usuario  = "sa";
            clave    = "123";
            cadena   = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
