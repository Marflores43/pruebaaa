using pruebaaa;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace avance
{
    public interface IInventariable
    {
        int Existencias { get; }
        void Entrada(int cantidad);
        bool Salida(int cantidad);
    }

    public class Articulo
    {
        private double precio;

        public string Codigo { get; private set; }
        public string Nombre { get; set; }

        public double Precio
        {
            get { return precio; }
            set
            {
                if (value > 0)
                    precio = value;
            }
        }

        public Articulo(string codigo, string nombre, double precio)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
        }
    }

    public class Producto : Articulo, IInventariable
    {
        public int Existencias { get; private set; }

        public Producto(string codigo, string nombre, double precio, int existencias)
            : base(codigo, nombre, precio)
        {
            Existencias = existencias;
        }

        public void Entrada(int cantidad)
        {
            if (cantidad > 0)
                Existencias += cantidad;
        }

        public bool Salida(int cantidad)
        {
            if (cantidad <= 0 || cantidad > Existencias)
                return false;

            Existencias -= cantidad;
            return true;
        }
    }

    internal static class Program
    {
        public static List<Articulo> catalogo = new List<Articulo>();

        public static Articulo Buscar(string codigo)
        {
            foreach (Articulo articulo in catalogo)
            {
                if (articulo.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase))
                    return articulo;
            }

            return null;
        }

        public static bool Agregar(Articulo articulo)
        {
            if (articulo == null || Buscar(articulo.Codigo) != null)
                return false;

            catalogo.Add(articulo);
            return true;
        }

        public static bool Eliminar(string codigo)
        {
            Articulo articulo = Buscar(codigo);

            if (articulo == null)
                return false;

            catalogo.Remove(articulo);
            return true;
        }

        public static bool CambiarPrecio(string codigo, double nuevoPrecio)
        {
            Articulo articulo = Buscar(codigo);

            if (articulo == null || nuevoPrecio <= 0)
                return false;

            articulo.Precio = nuevoPrecio;
            return true;
        }

        private static void InicializarDatos()
        {
            catalogo.Clear();
            Agregar(new Producto("P01", "Cuaderno", 35, 20));
            Agregar(new Producto("P02", "Lapiz", 6, 50));
            Agregar(new Producto("P03", "Pluma", 12, 0));
            Agregar(new Producto("P04", "Goma", 8, 0));
            Agregar(new Producto("P05", "Compas", 45, 1));
        }

        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            InicializarDatos();
            Application.Run(new Form1());
        }
    }
}
