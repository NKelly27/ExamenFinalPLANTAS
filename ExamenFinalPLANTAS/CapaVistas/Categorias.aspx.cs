using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ExamenFinalPLANTAS.CapaVistas
{
    public partial class Categorias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }

        private void LlenarGrid()
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Categorias", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e) // Guardar
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categorias (NombreCategoria) VALUES (@NombreCategoria); SELECT SCOPE_IDENTITY();", con))
            {
                cmd.Parameters.AddWithValue("@NombreCategoria", tNombreCategoria.Text.Trim());

                try
                {
                    con.Open();
                    object resultado = cmd.ExecuteScalar();
                    int nuevoId = Convert.ToInt32(resultado);
                    tCategoriasId.Text = nuevoId.ToString();

                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al guardar: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e) // Eliminar
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Categorias WHERE CategoriasId = @CategoriasId", con))
            {
                cmd.Parameters.AddWithValue("@CategoriasId", tCategoriasId.Text.Trim());

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al eliminar: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button3_Click(object sender, EventArgs e) // Modificar
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Categorias SET NombreCategoria = @NombreCategoria WHERE CategoriasId = @CategoriasId", con))
            {
                cmd.Parameters.AddWithValue("@NombreCategoria", tNombreCategoria.Text.Trim());
                cmd.Parameters.AddWithValue("@CategoriasId", tCategoriasId.Text.Trim());

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al modificar: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button4_Click(object sender, EventArgs e) // Consultar
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Categorias WHERE CategoriasId = @CategoriasId", con))
            {
                cmd.Parameters.AddWithValue("@CategoriasId", tCategoriasId.Text.Trim());

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        tNombreCategoria.Text = reader["NombreCategoria"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Categoría no encontrada');</script>");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error al consultar: " + ex.Message + "');</script>");
                }
            }
        }

        private void LimpiarCampos()
        {
            tCategoriasId.Text = string.Empty;
            tNombreCategoria.Text = string.Empty;
        }
    }
}