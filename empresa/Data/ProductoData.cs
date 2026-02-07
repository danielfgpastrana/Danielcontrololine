using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Models;

namespace Data
{
    public class producData
    {
        public static bool Registrar(produc oproduc)
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("nuevo", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", oproduc.Id);
                cmd.Parameters.AddWithValue("@nombre", oproduc.Nombre);
                cmd.Parameters.AddWithValue("@descripcion", oproduc.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", oproduc.Precio);
                cmd.Parameters.AddWithValue("@fecahCreacion", oproduc.FechaCreacion);
                cmd.Parameters.AddWithValue("@estado", oproduc.Estado);

                try
                {
                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static bool Modificar(produc oproduc)
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("editar", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", oproduc.Id);
                cmd.Parameters.AddWithValue("@nombre", oproduc.Nombre);
                cmd.Parameters.AddWithValue("@descripcion", oproduc.Descripcion);
                cmd.Parameters.AddWithValue("@Precio", oproduc.Precio);
                cmd.Parameters.AddWithValue("@fecahCreacion", oproduc.FechaCreacion);
                cmd.Parameters.AddWithValue("@estado", oproduc.Estado);

                try
                {
                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

        public static List<produc> Listar()
        {
            List<produc> oListaproduc = new List<produc>();
            using (SqlConnection oConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("listar", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader()) {
                        
                        while (dr.Read())
                        {
                            oListaproduc.Add(new produc() {
                                Id = Convert.ToInt32(dr["Id"]),
                                Id = dr["Id"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                Precio = dr["Precio"].ToString(),
                                FechaCreacion = Convert.ToDateTime(dr["FechaCreacion"].ToString()),
                                Estado = dr["Estado"].ToString()
                            });
                        }

                    }



                    return oListaproduc;
                }
                catch (Exception ex)
                {
                    return oListaproduc;
                }
            }
        }

        public static produc Obtener(int idproduc)
        {
            produc oproduc = new produc();
            using (SqlConnection oConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("obtener", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", idproduc);

                try
                {
                    oConexion.Open();
                    cmd.ExecuteNonQuery();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {

                        while (dr.Read())
                        {
                            oproduc = new produc()
                            {
                                Idproduc = Convert.ToInt32(dr["Id"]),
                                DocumentoIdentidad = dr["Id"].ToString(),
                                Nombres = dr["Nombre"].ToString(),
                                Telefono = dr["Descripcion"].ToString(),
                                Correo = dr["Precio"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaCreacion"].ToString()),
                                Ciudad = dr["Estado"].ToString()
                            };
                        }

                    }



                    return oproduc;
                }
                catch (Exception ex)
                {
                    return oproduc;
                }
            }
        }

        public static bool Eliminar(int id)
        {
            using (SqlConnection oConexion = new SqlConnection(Conexion.rutaConexion))
            {
                SqlCommand cmd = new SqlCommand("eliminar", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }

    }
}