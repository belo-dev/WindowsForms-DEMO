using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservaBus
{
    public partial class FormReserva : Form
    {
        public string Plaza { get; set; }
        public string NombreCliente { get; set; }

        public FormReserva(string plaza)
        {
            this.Plaza = plaza;
            this.NombreCliente = "";
            InitializeComponent();
            labelNumeroButaca.Text = !string.IsNullOrEmpty(plaza)? plaza : "";
        }

        private void nombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void Guardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNombre.Text))
            {
                MessageBox.Show("Por favor, introduzca un nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Guardar los valores en las propiedades públicas para que Form1 los lea después
            this.Plaza = labelNumeroButaca.Text;
            this.NombreCliente = textBoxNombre.Text;

            // Preguntar al usuario si desea imprimir y capturar la respuesta correctamente
            var respuesta = MessageBox.Show("¿Desea imprimir el comprobante de la reserva?", "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    // Asegurar que el evento PrintPage está suscrito (si no lo está, suscribimos)
                    if (printDocument1 != null)
                    {
                        // Si por alguna razón no hay suscripción, suscribimos al manejador local
                        printDocument1.PrintPage -= printDocument1_PrintPage;
                        printDocument1.PrintPage += printDocument1_PrintPage;

                        printDocument1.Print();
                    }
                    else
                    {
                        MessageBox.Show("Componente de impresión no disponible.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Formateo y contenido del comprobante
            var g = e.Graphics;
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int lineHeight;
            using (var titleFont = new Font("Arial", 14, FontStyle.Bold))
            using (var boldFont = new Font("Arial", 10, FontStyle.Bold))
            using (var regularFont = new Font("Arial", 10, FontStyle.Regular))
            {
                // Título
                g.DrawString("COMPROBANTE DE RESERVA", titleFont, Brushes.Black, left, top);
                lineHeight = (int)titleFont.GetHeight(g) + 8;
                top += lineHeight;

                // Separador
                g.DrawString(new string('-', 40), regularFont, Brushes.Black, left, top);
                lineHeight = (int)regularFont.GetHeight(g) + 4;
                top += lineHeight;

                // Datos principales
                g.DrawString("Plazas:", boldFont, Brushes.Black, left, top);
                g.DrawString(Plaza ?? "", regularFont, Brushes.Black, left + 80, top);
                top += lineHeight;

                g.DrawString("Nombre:", boldFont, Brushes.Black, left, top);
                g.DrawString(NombreCliente ?? "", regularFont, Brushes.Black, left + 80, top);
                top += lineHeight;

                // Pie
                top += 10;
                g.DrawString(new string('-', 40), regularFont, Brushes.Black, left, top);
                top += lineHeight;
                g.DrawString("Gracias por su reserva.", regularFont, Brushes.Black, left, top);
            }

            e.HasMorePages = false; 
        }
    }
}
