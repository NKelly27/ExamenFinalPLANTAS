using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ExamenFinalPLANTAS.CapaVistas
{
    public partial class Reporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarReporte();
            }
        }

        private void LlenarReporte()
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT c.NombreCategoria, COUNT(p.PLantaId) AS CantidadPlantas
                FROM Categorias c
                LEFT JOIN Plantas p ON c.CategoriasId = p.CategoriasId
                GROUP BY c.NombreCategoria", con))
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al generar reporte: " + ex.Message + "');</script>");
                }
            }
        }
    }
}