using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ExamenFinalPLANTAS.CapaVistas
{
    public partial class Plantas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LlenarGrid();
            }
        }

        protected void LlenarGrid()
        {
            string constr = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Plantas", con))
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
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "INSERT INTO Plantas (NombrePlanta, Especie, Descripcion, CategoriasId) " +
                "VALUES (@NombrePlanta, @Especie, @Descripcion, @CategoriasId); " +
                "SELECT SCOPE_IDENTITY();", conexion))
            {
                comando.Parameters.AddWithValue("@NombrePlanta", tNombrePlanta.Text.Trim());
                comando.Parameters.AddWithValue("@Especie", tEspecie.Text.Trim());
                comando.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@CategoriasId", Convert.ToInt32(tCategoriasId.Text.Trim()));

                try
                {
                    conexion.Open();
                    object resultado = comando.ExecuteScalar();
                    int nuevoId = Convert.ToInt32(resultado);
                    tPLantaId.Text = nuevoId.ToString();
                    LlenarGrid();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e) // Eliminar
        {
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand("DELETE FROM Plantas WHERE PLantaId = @PLantaId", conexion))
            {
                comando.Parameters.AddWithValue("@PLantaId", tPLantaId.Text.Trim());

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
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
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand(
                "UPDATE Plantas SET NombrePlanta = @NombrePlanta, Especie = @Especie, Descripcion = @Descripcion, CategoriasId = @CategoriasId " +
                "WHERE PLantaId = @PLantaId", conexion))
            {
                comando.Parameters.AddWithValue("@PLantaId", tPLantaId.Text.Trim());
                comando.Parameters.AddWithValue("@NombrePlanta", tNombrePlanta.Text.Trim());
                comando.Parameters.AddWithValue("@Especie", tEspecie.Text.Trim());
                comando.Parameters.AddWithValue("@Descripcion", tDescripcion.Text.Trim());
                comando.Parameters.AddWithValue("@CategoriasId", Convert.ToInt32(tCategoriasId.Text.Trim()));

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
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
            string connectionString = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            using (SqlCommand comando = new SqlCommand("SELECT * FROM Plantas WHERE PLantaId = @PLantaId", conexion))
            {
                comando.Parameters.AddWithValue("@PLantaId", tPLantaId.Text.Trim());

                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    if (reader.Read())
                    {
                        tNombrePlanta.Text = reader["NombrePlanta"].ToString();
                        tEspecie.Text = reader["Especie"].ToString();
                        tDescripcion.Text = reader["Descripcion"].ToString();
                        tCategoriasId.Text = reader["CategoriasId"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Planta no encontrada.');</script>");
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
            tPLantaId.Text = string.Empty;
            tNombrePlanta.Text = string.Empty;
            tEspecie.Text = string.Empty;
            tDescripcion.Text = string.Empty;
            tCategoriasId.Text = string.Empty;
        }
    }
}