using System.Data.SQLite;
using System.IO;
using System.Linq;

namespace ReservaBus
{
    public partial class FormPrincipal : Form
    {
        // colección de botones que el usuario ha marcado como seleccionados temporalmente
        private List<Button> asientosSeleccionados = new List<Button>();

        // lista global con los números de asiento ya reservados (se usa para pintar botones en rojo)
        private List<string> asientosReservados = new List<string>();

        public FormPrincipal()
        {
            InitializeComponent();
            // crear las columnas del ListView
            CrearColumnasListView();
            // cargar reservas desde el CSV (inicializa asientosReservados)
            CargarReservas();
            // generar los botones que representan los asientos en el panel
            CreateSeatButtons();
        }
        private void CrearColumnasListView()
        {
            // configurar las columnas del ListView que mostrará las reservas
            registroReservas.Columns.Add("Número de butaca", 290);
            registroReservas.Columns.Add("Nombre", 290);
        }

        private void botonesReservados(Button btn)
        {
            // pintar el botón en rojo si su número está en la lista de asientos reservados
            if (asientosReservados.Contains(btn.Text))
                btn.BackColor = Color.Red; // asiento reservado
            else
                btn.BackColor = Color.Gray; // asiento disponible
        }

        private void CreateSeatButtons()
        {
            // limpiadita preventiva
            mapaButacas.Controls.Clear();

            //distribución de asientos
            int rows = 5;     // número de filas
            int cols = 4;     // número de columnas por fila
            int seatSize = 50;
            int spacing = 5;  // espacio estándar
            int groupGap = 50; // espacio extra tras las 2 primeras columnas

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Button btn = new Button
                    {
                        Size = new Size(seatSize, seatSize)
                    };

                    // Calcular X aplicando gap extra a partir de la tercera columna
                    int x = j * (seatSize + spacing);
                    if (j >= 2) x += groupGap;

                    int y = i * (seatSize + spacing);

                    btn.Location = new Point(x, y);

                    // Etiqueta con el número de butaca
                    btn.Text = (i * cols + j + 1).ToString();

                    // Pintar según si está reservado o no
                    botonesReservados(btn);

                    // Evento para seleccionar / deseleccionar (si no está reservado)
                    btn.Click += Asientos_Click;

                    btn.Margin = new Padding(3);

                    mapaButacas.Controls.Add(btn);
                }
            }
        }

        private void CargarReservas()
        {
            registroReservas.Items.Clear();

            // Asegurar que la lista de asientos reservados se reinicia antes de leer el archivo
            asientosReservados.Clear();

            // Si no existe el archivo, crear uno con cabecera (usaremos ';' como separador) y salir
            const string fileName = "reserva.csv";
            if (!File.Exists(fileName))
            {
                using (var sw = new StreamWriter(fileName))
                {
                    sw.WriteLine("Número de butaca;Nombre");
                }
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    // Leer cabecera (si la hay) y detectar separador (compatibilidad con archivos antiguos)
                    string header = reader.ReadLine();
                    if (header == null) return;

                    char sep = header.Contains(';') ? ';' : ',';

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        string[] values = line.Split(sep);

                        // Evitar acceder fuera de rango si la línea está mal formada
                        string numeroButaca = values.Length > 0 ? values[0] : "";
                        string nombre = values.Length > 1 ? values[1] : "";

                        ListViewItem item = new ListViewItem(numeroButaca);
                        item.SubItems.Add(nombre);

                        // Registrar butacas reservadas para pintar los botones.
                        // Soportamos listas en el campo "Número de butaca" (ej: "1, 2,3")
                        if (!string.IsNullOrWhiteSpace(numeroButaca))
                        {
                            var seats = numeroButaca.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                    .Select(s => s.Trim());
                            foreach (var s in seats)
                            {
                                if (!string.IsNullOrEmpty(s) && !asientosReservados.Contains(s))
                                    asientosReservados.Add(s);
                            }
                        }

                        registroReservas.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar reservas: " + ex.Message);
            }

            // Después de cargar la información, refrescar los botones para aplicar los cambios de color
            CreateSeatButtons();
        }

        private void GuardarReservasEnArchivo()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter("reserva.csv"))
                {
                    // Usar ';' como separador de columnas para preservar comas dentro del campo "Número de butaca"
                    writer.WriteLine("Número de butaca;Nombre");

                    // Escribir cada reserva del ListView de forma segura (comprobando subitems)
                    foreach (ListViewItem item in registroReservas.Items)
                    {
                        string numero = item.SubItems.Count > 0 ? item.SubItems[0].Text : "";
                        string nombre = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";

                        // Mantener comas dentro del campo "numero" (lista de asientos)
                        string line = string.Join(";", numero, nombre);
                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar reservas: " + ex.Message);
            }
        }

        private void Asientos_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // Si el asiento ya está marcado como reservado (rojo), no permitir cambios
            if (btn.BackColor == Color.Red)
            {
                MessageBox.Show("Este asiento ya está reservado.");
                return;
            }

            // Toggle selección: disponible (verde) -> seleccionado (amarillo) -> volver a disponible
            if (btn.BackColor == Color.Gray)
            {
                btn.BackColor = Color.Yellow;
                asientosSeleccionados.Add(btn);
                btnGuardarReserva.Enabled = true;
            }
            else if (btn.BackColor == Color.Yellow)
            {
                btn.BackColor = Color.Gray;
                asientosSeleccionados.Remove(btn);
                if(asientosSeleccionados.Count() == 0)
                {
                    btnGuardarReserva.Enabled = false;
                }
            }
        }

        private void btnGuardarReserva_Click(object sender, EventArgs e)
        {
            // Validar selección
            if (asientosSeleccionados.Count == 0)
            {
                MessageBox.Show("Debe seleccionar al menos un asiento.");
                return;
            }

            // Construir cadena con los asientos seleccionados (por defecto)
            string initialPlazas = string.Join(", ", asientosSeleccionados.Select(b => b.Text));

            // Abrir formulario modal para completar datos de la reserva
            FormReserva reserva = new FormReserva(initialPlazas);
            var result = reserva.ShowDialog(); // <-- usar modal para esperar la respuesta del usuario
            if (result != DialogResult.OK)
            {
                // Usuario canceló: no se hacen cambios
                return;
            }
            btnGuardarReserva.Enabled = false;
            // Obtener las plazas definitivas (puede haber sido editada en el diálogo)
            string plazasDefinitivas = reserva.Plaza ?? initialPlazas;

            // Normalizar y obtener lista de plazas nuevas
            var newSeats = plazasDefinitivas
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList();

            // Actualizar lista de asientos reservados y colorear botones de forma consistente
            foreach (var seat in newSeats)
            {
                if (!asientosReservados.Contains(seat))
                    asientosReservados.Add(seat);

                // Buscar botón correspondiente y pintarlo de rojo
                var button = mapaButacas.Controls.OfType<Button>().FirstOrDefault(b => b.Text == seat);
                if (button != null) button.BackColor = Color.Red;
            }

            // Crear ListViewItem con los datos devueltos por el formulario Reserva
            ListViewItem item = new ListViewItem(plazasDefinitivas);
            item.SubItems.Add(reserva.NombreCliente ?? "");
            registroReservas.Items.Add(item);

            // Persistir y recargar para mantener sincronizado el CSV y los botones
            GuardarReservasEnArchivo();
            CargarReservas();

            // Limpiar selección temporal
            asientosSeleccionados.Clear();
        }
    }
}

