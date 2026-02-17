using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections;
using System.Web.UI.WebControls;

namespace IntranetDocs {
    class MySQL {
        private  MySqlDataReader reader;
        private  MySqlConnection conn = null;
        private MySqlConnection conn2 = null;

        public MySQL() {
            if (conn == null)
                conn = new MySqlConnection("server=192.168.42.8;database=intranet;uid=root;password=iso9001");

            if (conn2 == null)
                conn2 = new MySqlConnection("server=192.168.42.8;database=sifriranje;uid=root;password=iso9001");
        }

        public  int getNextOrdinal(string publisher, string documentType) {
            try {
                if (string.IsNullOrEmpty(publisher)) {
                    return 0;
                }
                if (string.IsNullOrEmpty(documentType)) {
                    return 0;
                }
                int result = 0;
                MySqlCommand command = new MySqlCommand("SELECT IFNULL(max(rbroj) + 1,1) FROM dokumenti where od = '" + publisher + "' AND vrsta = '" + documentType + "'", GetConnection());
                reader = null;
                try {
                    reader = command.ExecuteReader(); 
                    if (reader.Read()) {
                        result = reader.GetInt32(0);

                    }
                }
                catch { }
                reader.Close();

                return result;
            }
            catch {
                if (reader!= null && reader.IsClosed == false) {
                    reader.Close();
                }
                return 0;
            }
        }

        public string GetZanimanjeByLanguage(string zanimanjeBS)
        {
            MySqlCommand command = new MySqlCommand("SELECT nazive FROM zaposlenja_favourite WHERE naziv like '%" + zanimanjeBS + "%'", GetConnection2());
            reader = null;
            string zanimanjeEN = zanimanjeBS;
            try {
                reader = command.ExecuteReader();
                if (reader.Read()) {
                    zanimanjeEN = reader["nazive"] is DBNull ? zanimanjeBS : reader.GetString("nazive");
                }
            } catch (Exception ex){
                Console.Write(ex.StackTrace);
            }

            reader.Close();

            return zanimanjeEN;
        }

        public void CreateConnection() {
            if (conn != null && conn.State != System.Data.ConnectionState.Open) {
                conn.Open();
            }
        }
        public void CreateConnection2() {
            if (conn2 != null && conn2.State != System.Data.ConnectionState.Open) {
                conn2.Open();
            }
        }


        public void CloseConnection() {
            if ((conn != null) && (conn.State != System.Data.ConnectionState.Closed)) {
                conn.Close();
            }
        }
        public void CloseConnection2() {
            if ((conn2 != null) && (conn2.State != System.Data.ConnectionState.Closed)) {
                conn2.Close();
            }
        }

        public MySqlConnection GetConnection() {
            CreateConnection();

            return conn;
        }

        public MySqlConnection GetConnection2() {
            CreateConnection2();

            return conn2;
        }

        
    }
}
