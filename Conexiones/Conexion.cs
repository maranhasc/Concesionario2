using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.OleDb;
using System.Collections.ObjectModel;
using Concesionario2.Models;
using System.Data;
using System.Windows;
using System.Data.Common;
using System.Data.SqlClient;

namespace Concesionario2.Conexiones
{
    public class Conexion
    {
        // Creamos una variable de referencia a la cadena de conexión almacenada en la configuración del proyecto.

        //private string cadenaConexion = Server=tcp:dam2023-di.database.windows.net,1433;Initial Catalog=prueba1;Persist Security Info=False;User ID=usuario;Password={your_password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30";

        private string cadenaConexion = "Server=tcp:sdam-sosa.database.windows.net,1433;Initial Catalog=Sdam2;Persist Security Info=False;User ID=Alexsosa17;Password=Asosa17404;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        // Variables para recuperar información de la Base de datos
        //private OleDbConnection CN;
        //private OleDbCommand CMD;
        //private OleDbDataReader RDR;

        private SqlConnection CN;
        private SqlCommand CMD;
        private SqlDataReader RDR;


        public ObservableCollection<CCoche> ObtenerCoches()
        {
            // Instanciamos la variable CN pasandole a su constructor la variable "cadenaConexion".
            CN = new SqlConnection(cadenaConexion);
            // Instanciamos la variable CMD pasandole a su constructor la instrucción OleDb que debe ejecutar
            // así como  la variable CN que le indica en que base de datos debe ejecutar dicha instrucción.
            CMD = new SqlCommand("SELECT * FROM Coches", CN);
            // Tipo de comando.
            CMD.CommandType = CommandType.Text;

            // Creamos una colección de tipo CCoche que "envuelve"
            // a los registros de la tabla que se van a recuperar.
            ObservableCollection<CCoche> ListaDeCoches =
                new ObservableCollection<CCoche>();

            try // Intentamos...
            {
                CN.Open(); // Abrir la conexión.
                RDR = CMD.ExecuteReader(); // Ejecutar la instrucción OleDb SELECT.

                while (RDR.Read()) // recorrer todos los registros.
                {

                    // Crear un objecto que "envuelve" el registro actual.
                    CCoche cocheActual = new CCoche();
                    cocheActual.Modelo = (string)RDR["Modelo"];
                    cocheActual.Motor = (string)RDR["Motor"];
                    cocheActual.Stock = (string)RDR["Stock"];
                    cocheActual.Precio = (string)RDR["Precio"];
                    cocheActual.Año = (string)RDR["Año"];


                    // Agregar el objeto a la coleccion.
                    ListaDeCoches.Add(cocheActual);
                }
            }
            catch (Exception ex)
            {

                throw ex; // Lanzamos excepción.
            }
            finally
            {
                CN.Close(); // Cerramos la conexión.
            }

            return ListaDeCoches; // Regresamos la lista.
        }

        // Método que inserta un nuevo coche en la tabla.
        public void GuardarNuevoCoche(CCoche nuevoCoche)
        {
            CN = new SqlConnection(cadenaConexion);
            CMD = new SqlCommand();
            CMD.Connection = CN;
            CMD.CommandType = CommandType.Text;


            CMD.CommandText = "INSERT INTO Coches (Modelo, Motor, Stock, Precio,Año) VALUES (@p1,@p2,@p3,@p4,@p5);";


            //// establecemos los valores que tomarán los parámetros de la instrucción OleDb.
            CMD.Parameters.AddWithValue("@p1", nuevoCoche.Modelo);
            CMD.Parameters.AddWithValue("@p2", nuevoCoche.Motor);
            CMD.Parameters.AddWithValue("@p3", nuevoCoche.Stock);
            CMD.Parameters.AddWithValue("@p4", nuevoCoche.Precio);
            CMD.Parameters.AddWithValue("@p5", nuevoCoche.Año);


            // Insertamos registro sin utilizar parámetros
            //CMD.CommandText = "INSERT INTO Coches VALUES ('" + nuevoCoche.Modelo + "', '" + nuevoCoche.Motor + "', '" + nuevoCoche.Stock + "', " +
            //        "'" + nuevoCoche.Precio + "')";


            CN.Open();
            CMD.ExecuteNonQuery();

            MessageBox.Show("Registro agregado exitosamente");


            CN.Close();



        }

        public int BorrarCoche(string modelo)
        {
            CN = new SqlConnection(cadenaConexion);
            CMD = new SqlCommand("DELETE FROM Coches WHERE Modelo = @p0", CN);
            CMD.CommandType = CommandType.Text;
            CMD.Parameters.AddWithValue("@p0", modelo);

            // Eliminamos registro sin parámetros
            //CMD = new OleDbCommand("DELETE FROM Coches WHERE ISBN = '" + motor + "'", CN);


            try
            {
                CN.Open();
                return CMD.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CN.Close();
            }
        }

        public int ActualizarCocheExistente(string modelo, string motor, string stock,
           string precio, string año)
        {
            CN = new SqlConnection(cadenaConexion);
            //CMD = new OleDbCommand
            //("UPDATE Coches " +
            //"SET Modelo = @p1, ISBN = @p2, Stock = @p3, Precio = @p4 " +
            //"WHERE ISBN = @p2", CN);

            //CMD.CommandType = CommandType.Text;


            //CMD.Parameters.AddWithValue("@p1", modelo);
            //CMD.Parameters.AddWithValue("@p2", motor);
            //CMD.Parameters.AddWithValue("@p3", stock);
            //CMD.Parameters.AddWithValue("@p4", precio);


            //Actualizamos registro sin parámetros
            CMD.CommandType = CommandType.Text;
            CMD = new SqlCommand("UPDATE Coches SET Modelo = '" + modelo + "',Motor = '" + motor + "',  Stock = '" + stock + "', " + " Precio = '" + precio + "',  Año = '" + año + "' WHERE Modelo ='" + modelo + "'", CN);
           


            try
            {
                CN.Open();
                return CMD.ExecuteNonQuery();// Devuelve el número de filas afectadas en este caso debe ser 1.
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                CN.Close();
            }
        }

    }
}
