using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using Concesionario2.Conexiones;
using Concesionario2.Models;

namespace Concesionario2.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {

        private Conexion conexionDeDatos;

        public ICommand ComandoNuevo { get; set; }
        public ICommand ComandoGuardar { get; set; }
        public ICommand ComandoEliminar { get; set; }
        public ICommand ComandoModificar { get; set; }
        public ICommand ComandoActualizar { get; set; }
        public ICommand ComandoCancelar { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public MainViewModel()
        {
            conexionDeDatos = new Conexion();

            ListaCoches = conexionDeDatos.ObtenerCoches();


            ActivarControlB1 = true;
            ActivarControlB2 = true;
            ActivarControlB3 = true;

            ComandoNuevo = new Command(AccionNuevo);
            ComandoGuardar = new Command(AccionGuardar);
            ComandoEliminar = new Command(AccionEliminar);
            ComandoModificar = new Command(AccionModificar);
            ComandoActualizar = new Command(AccionActualizar);
            ComandoCancelar = new Command(AccionCancelar);


        }

        private ObservableCollection<CCoche> listaCoches;

        public ObservableCollection<CCoche> ListaCoches
        {
            get { return listaCoches; }
            set
            {
                listaCoches = value;
                OnPropertyChanged("ListaCoches");
            }
        }

        private CCoche cocheSeleccionado;
        public CCoche CocheSeleccionado
        {
            get { return cocheSeleccionado; }
            set
            {
                cocheSeleccionado = value;
                OnPropertyChanged("CocheSeleccionado");

                if (cocheSeleccionado != null)

                {



                    Modelo = cocheSeleccionado.Modelo;
                    Motor = cocheSeleccionado.Motor;
                    Stock = cocheSeleccionado.Stock;
                    Precio = cocheSeleccionado.Precio;
                    Año = cocheSeleccionado.Año;
                }
            }
        }

        private string modelo;
        public string Modelo
        {
            get { return modelo; }
            set
            {
                modelo = value;
                OnPropertyChanged("Modelo");
            }
        }


        private string motor;
        public string Motor
        {
            get { return motor; }
            set
            {
                motor = value;
                OnPropertyChanged("Motor");
            }
        }

        private string stock;
        public string Stock
        {
            get { return stock; }
            set
            {
                stock = value;
                OnPropertyChanged("Stock");
            }
        }


        private string precio;
        public string Precio
        {
            get { return precio; }
            set
            {
                precio = value;
                OnPropertyChanged("Precio");
            }
        }

        private string año;
        public string Año
        {
            get { return año; }
            set
            {
                año = value;
                OnPropertyChanged("Año");
            }
        }
        private bool activarControlT;

        public bool ActivarControlT
        {
            get { return activarControlT; }
            set
            {
                activarControlT = value;
                OnPropertyChanged("ActivarControlT");
            }
        }


        private bool activarControlB1;

        public bool ActivarControlB1
        {
            get { return activarControlB1; }
            set
            {
                activarControlB1 = value;
                OnPropertyChanged("ActivarControlB1");
            }
        }

        private bool activarControlB2;

        public bool ActivarControlB2
        {
            get { return activarControlB2; }
            set
            {
                activarControlB2 = value;
                OnPropertyChanged("ActivarControlB2");
            }
        }
        private bool activarControlB3;
        public bool ActivarControlB3
        {
            get { return activarControlB3; }
            set
            {
                activarControlB3 = value;
                OnPropertyChanged("ActivarControlB3");
            }
        }

        private bool activarControlB4;
        public bool ActivarControlB4
        {
            get { return activarControlB4; }
            set
            {
                activarControlB4 = value;
                OnPropertyChanged("ActivarControlB4");
            }
        }

        private bool activarControlB5;
        public bool ActivarControlB5
        {
            get { return activarControlB5; }
            set
            {
                activarControlB5 = value;
                OnPropertyChanged("ActivarControlB5");
            }
        }

        private bool activarControlB6;
        public bool ActivarControlB6
        {
            get { return activarControlB6; }
            set
            {
                activarControlB6 = value;
                OnPropertyChanged("ActivarControlB6");
            }
        }


        private void AccionNuevo(object parametro)
        {

            ActivarControlT = true;

            ActivarControlB1 = false;
            ActivarControlB2 = false;
            ActivarControlB3 = false;
            ActivarControlB4 = true;
            ActivarControlB5 = false;
            ActivarControlB6 = true;


            Modelo = "";
            Motor = "";
            Stock = "";
            Precio = "";
            Año = "";

        }

        private void AccionEliminar(object parametro)
        {
            if (CocheSeleccionado != null)
            {
                MessageBoxResult ss = MessageBox.Show("¿Seguro que desea eliminar el Coche seleccionado?",
                        "Confirmar eliminacion de registro", MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);
                if (ss == MessageBoxResult.Yes)
                //if (MessageBox.Show("¿Seguro que desea eliminar el Coche seleccionado?",
                //       "Confirmar eliminacion de registro", MessageBoxButton.YesNo,
                //       MessageBoxImage.Warning) == MessageBoxResult.Yes) // Si al mostrar el cuadro de diálogo el usuario presiona el botón "yes" ...
                {

                    int resultado = 0;

                    try
                    {


                        resultado = conexionDeDatos.BorrarCoche(Modelo);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                    if (resultado > 0)// Por que afectó a un registro
                    {

                        ListaCoches.Remove(CocheSeleccionado);

                        Modelo = "";
                        Stock = "";
                        Motor = "";
                        Precio = "";
                        Año = "";
                    }
                }

                CocheSeleccionado = null;
            }
            else
            {
                MessageBox.Show("Tienes que seleccionar un Coche de la lista para poder borrarlo",
                    "Información", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void AccionModificar(object parametro)
        {

            if (CocheSeleccionado != null)
            {
                ActivarControlT = true;

                ActivarControlB1 = false;
                ActivarControlB2 = false;
                ActivarControlB3 = false;
                ActivarControlB4 = false;
                ActivarControlB5 = true;
                ActivarControlB6 = true;

            }
            else
            {
                //MessageBox.Show("Tienes que seleccionar un Coche de la lista para poder modificarlo",
                //    "Información", MessageBoxButton.OK, MessageBoxImage.Information);

                MessageBox.Show("Tienes que seleccionar un Coche de la lista para poder modificarlo");
            }


        }

        private void AccionActualizar(object parametro)
        {

            try
            {


                int resultado = 0;


                resultado = conexionDeDatos.ActualizarCocheExistente(Modelo, Motor,
                    Stock, Precio, Año);


                if (resultado > 0) // si se actualizó el registro en la tabla ...
                {
                    MessageBox.Show("Coche modificado", "Información", MessageBoxButton.OK, MessageBoxImage.Information);


                    // Actualizamos ListaCoches para actualizar el ListBox
                    ListaCoches = conexionDeDatos.ObtenerCoches();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                ActivarControlT = false;

                ActivarControlB1 = true;
                ActivarControlB2 = true;
                ActivarControlB3 = true;
                ActivarControlB4 = false;
                ActivarControlB5 = false;
                ActivarControlB6 = false;


            }



        }


        private void AccionGuardar(object parametro)
        {
            CCoche nuevoCoche;



            try
            {

                nuevoCoche = new CCoche();

                nuevoCoche.Modelo = Modelo;
                nuevoCoche.Motor = Motor;
                nuevoCoche.Stock = Stock;
                nuevoCoche.Precio = Precio;
                nuevoCoche.Año = Año;

                conexionDeDatos.GuardarNuevoCoche(nuevoCoche);

                ListaCoches.Add(nuevoCoche);



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                ActivarControlT = false;

                ActivarControlB1 = true;
                ActivarControlB2 = true;
                ActivarControlB3 = true;
                ActivarControlB4 = false;
                ActivarControlB5 = false;
                ActivarControlB6 = false;

            }


        }

        private void AccionCancelar(object parametro)
        {

            CocheSeleccionado = null;

            Modelo = "";
            Motor = "";
            Stock = "";
            Precio = "";
            Año = "";

            ActivarControlT = false;
            ActivarControlB1 = true;
            ActivarControlB2 = true;
            ActivarControlB3 = true;
            ActivarControlB4 = false;
            ActivarControlB5 = false;
            ActivarControlB6 = false;



        }




    }
}
