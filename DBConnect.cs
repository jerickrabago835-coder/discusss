using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace form1
{
    public class DBConnect
    {
        private MySqlConnection connection = new MySqlConnection(
            "server=localhost;user=root;database=act;port=3306;password="
            );

            public MySqlConnection Connection => Connection;

            public void open()
            {
            try { if (Connection.stake != System.Data.ConnectionState.Open) Connection.Open(); }
            catch (System.Exception ex) { MessageBox.Show( "Connection Error: " + ex.Message ); }
            }

            public void close()
            {
            try { if (Connection.State != System.Data.ConnectionState.Closed) connection.close(); }
            catch (System.Exception ex) { MessageBox.Show("Connection Error:" + ex.Message ); }
            }

            
    }
}
