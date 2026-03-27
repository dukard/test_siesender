using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.IO;
using SIEsender;

namespace test_siesender
{
    public partial class index : System.Web.UI.Page
    {
        SqlConnection cnx1;
        String cns1 = "";
        DataTable dt1;
        SqlCommand sqlCmd1;
        SqlDataAdapter sqlDa1;
        string ERROR = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            cns1 = "Data Source=localhost;Initial Catalog=autoline_mb_gonza; Integrated Security=True";
            dt1 = new DataTable();
            if (select_sql(cns1, "dt1", "Leyendo Structura de tablas (SQL)", "select * from struc_tabla order by agencia,indice"))
            {
                gv.DataSource = dt1;
                gv.DataBind();
            }
            else Response.Write(ERROR);            
        }


        private bool select_sql(string conn_string, string datatabla, string mensaje, string sql_inst)
        {
            try
            {
                cnx1 = new SqlConnection(conn_string);
                cnx1.Open();
                sqlCmd1 = new SqlCommand(sql_inst, cnx1);
                sqlDa1 = new SqlDataAdapter(sqlCmd1);

                if (datatabla == "dt1") sqlDa1.Fill(dt1);

                cnx1.Close();
                cnx1.Dispose();
                cnx1 = null;
                sqlCmd1.Dispose();
                sqlCmd1 = null;
                sqlDa1.Dispose();
                sqlDa1 = null;
                return true;
            }
            catch (Exception ex)
            {
                ERROR=ex.ToString();
                return false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            DateTime hoy;
            string partenombre;

            siesend obj = new siesend();
            hoy = DateTime.Now;
            partenombre = hoy.ToString("dd") + "_" + hoy.ToString("MM") + "_" + hoy.ToString("yyyy") + "a" + hoy.ToString("HH") + "-" + hoy.ToString("mm");
            string ruta = @".\excel" + @"\reporteSIE_" + @"" + partenombre + @".xlsx";
            Response.Write( obj.email_excel("caronesite@gmail.com",dt1,ruta));
            dt1.Dispose();
            dt1 = null;
        }




    }
}