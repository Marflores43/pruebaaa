using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pruebaaa
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormProductos frm = new FormProductos();
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Proveedores");
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Categorías");
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Compras");
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Inventario");
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Ventas");
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Reportes");
        }
    }
}
