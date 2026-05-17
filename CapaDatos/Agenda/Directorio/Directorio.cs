using CapaEntidades.Agenda.Directorio;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Reflection.Metadata;
using System.Text;
using EntidadesDirectorio = CapaEntidades.Agenda.Directorio;

namespace CapaDatos.Agenda.Directorio
{
    public class Directorio
    {
        private readonly string conexionBaseDatos = "";

        public Directorio(string cadenaConexion)
        {
            conexionBaseDatos = cadenaConexion;
        }

        public bool Agregar(EntidadesDirectorio.Contacto contacto)
        {
            bool seGuardo = false;
            SqlConnection conexion = new SqlConnection();
            SqlCommand comandoSql = new SqlCommand();

            conexion.ConnectionString = conexionBaseDatos;
            conexion.Open();

            comandoSql.Connection = conexion;
            comandoSql.CommandType = CommandType.Text;
            comandoSql.CommandText =
                "INSERT INTO DIR_CONTACTOS (NOMBRE, APELLIDOS, TELEFONO) \n" +
                "VALUES (@NOMBRE, @APELLIDOS, @TELEFONO);";

            comandoSql.Parameters.Add("@NOMBRE", SqlDbType.VarChar).Value = contacto.Nombre;
            comandoSql.Parameters.Add("@APELLIDOS", SqlDbType.VarChar).Value = contacto.Apellidos;
            comandoSql.Parameters.Add("@TELEFONO", SqlDbType.VarChar).Value = contacto.Telefono;

            int filasGuardadas = comandoSql.ExecuteNonQuery();
            
            comandoSql.Dispose();
            conexion.Close();
            conexion.Dispose();

            if (filasGuardadas > 0)
            {
                seGuardo = true;
            }

            return seGuardo;
            
            //seGuardo = filasGuardadas > 0 ? true : false;            
            //return seGuardo;
        }

        public EntidadesDirectorio.Contacto BuscarPorNombre(string nombre)
        {
            EntidadesDirectorio.Contacto contacto = new EntidadesDirectorio.Contacto();
            SqlConnection conexion = new SqlConnection(conexionBaseDatos);
            SqlCommand comandoSql = conexion.CreateCommand();

            comandoSql.CommandType = CommandType.Text;
            comandoSql.CommandText =
                "SELECT " +
                "   ID, \n" +
                "   NOMBRE, \n" +
                "   APELLIDOS, \n" +
                "   TELEFONO \n" +
                "FROM \n" +
                "   DIR_CONTACTOS \n" +
                "WHERE \n" +
                "   NOMBRE LIKE @NOMBRE " +
                "   OR APELLIDO LIKE @NOMBRE;";

            comandoSql.Parameters.Add("@NOMBRE", SqlDbType.VarChar).Value = $"%{nombre}%";

            conexion.Open();
            SqlDataReader datosSql = comandoSql.ExecuteReader(CommandBehavior.CloseConnection);

            if (datosSql.Read())
            {
                contacto = new EntidadesDirectorio.Contacto()
                {
                    ID = datosSql.GetInt32("ID"),
                    Nombre = datosSql.GetString("NOMBRE"),
                    Apellidos = datosSql.GetString("APELLIDOS"),
                    Telefono = datosSql.GetString("TELEFONO")
                };
            }
            datosSql.Close();
            comandoSql.Dispose();
            conexion.Dispose();

            return contacto;
        }

        public List<Contacto> BuscarTodos() 
        {
            List<Contacto> contactos = new List<Contacto>();

            using SqlConnection conexion = new SqlConnection(conexionBaseDatos);
            conexion.Open();

            using SqlCommand comandoSql = conexion.CreateCommand();
            comandoSql.CommandText =
                "SELECT * FROM DIR_CONTACTOS";
            
            using SqlDataReader datosSql = comandoSql.ExecuteReader();

            while(datosSql.Read()) 
            {
                Contacto contacto = MapearContacto(datosSql);
                contactos.Add(contacto);
            }

            return contactos;
        }

        public bool Actualizar(Contacto contacto)
        {
            using SqlConnection conexion = new SqlConnection(conexionBaseDatos);
            using SqlCommand comando = conexion.CreateCommand();
            
            comando.CommandText =
                "UPDATE DIR_CONTACTOS SET \n" +
                "   NOMBRE = @NOMBRE, \n" +
                "   APELLIDOS = @APELLIDOS, \n" +
                "   TELEFONO = @TELEFONO \n" +
                "WHERE ID = @ID;";
            comando.Parameters.Add("@NOMBRE", SqlDbType.VarChar).Value = contacto.Nombre;
            comando.Parameters.Add("@APELLIDOS", SqlDbType.VarChar).Value = contacto.Apellidos;
            comando.Parameters.Add("@TELEFONO", SqlDbType.VarChar).Value = contacto.Telefono;
            comando.Parameters.Add("@ID", SqlDbType.Int).Value = contacto.ID;

            conexion.Open();

            return comando.ExecuteNonQuery() > 0;
        }

        public bool Borrar(int ID)
        {
            using (SqlConnection conexion = new SqlConnection(conexionBaseDatos))
            {
                using (SqlCommand comando = conexion.CreateCommand())
                {
                    conexion.Open();
                    comando.CommandText = "DELETE FROM DIR_CONTACTOS WHERE ID=@ID;";
                    comando.Parameters.AddWithValue("@ID", ID);
                    
                    return comando.ExecuteNonQuery() > 0;
                }
            }
        }

        private Contacto MapearContacto(SqlDataReader reader)
        {
            Contacto contacto = new Contacto();

            contacto.ID = Convert.ToInt32(reader["ID"]);
            contacto.Nombre = reader["NOMBRE"].ToString() ?? "";
            contacto.Apellidos = reader["APELLIDOS"].ToString() ?? string.Empty;
            contacto.Telefono = reader["TELEFONO"].ToString() ?? string.Empty;

            return contacto;
        }
    }
}
