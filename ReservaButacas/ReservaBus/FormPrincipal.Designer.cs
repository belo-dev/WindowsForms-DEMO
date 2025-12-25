namespace ReservaBus
{
    partial class FormPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            mapaButacas = new Panel();
            btnGuardarReserva = new Button();
            labelRegistro = new Label();
            labelMapaAsientos = new Label();
            registroReservas = new ListView();
            SuspendLayout();
            // 
            // mapaButacas
            // 
            mapaButacas.Location = new Point(55, 45);
            mapaButacas.Name = "mapaButacas";
            mapaButacas.Size = new Size(266, 290);
            mapaButacas.TabIndex = 0;
            // 
            // btnGuardarReserva
            // 
            btnGuardarReserva.BackColor = Color.FromArgb(128, 255, 128);
            btnGuardarReserva.Enabled = false;
            btnGuardarReserva.FlatAppearance.BorderSize = 0;
            btnGuardarReserva.FlatStyle = FlatStyle.Popup;
            btnGuardarReserva.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardarReserva.Location = new Point(55, 360);
            btnGuardarReserva.Name = "btnGuardarReserva";
            btnGuardarReserva.Size = new Size(266, 98);
            btnGuardarReserva.TabIndex = 3;
            btnGuardarReserva.Text = "Reservar";
            btnGuardarReserva.UseVisualStyleBackColor = false;
            btnGuardarReserva.Click += btnGuardarReserva_Click;
            // 
            // labelRegistro
            // 
            labelRegistro.AutoSize = true;
            labelRegistro.Font = new Font("Arial", 15.75F);
            labelRegistro.Location = new Point(571, 9);
            labelRegistro.Name = "labelRegistro";
            labelRegistro.Size = new Size(182, 24);
            labelRegistro.TabIndex = 5;
            labelRegistro.Text = "Lista de Reservas";
            // 
            // labelMapaAsientos
            // 
            labelMapaAsientos.AutoSize = true;
            labelMapaAsientos.Font = new Font("Arial", 15.75F);
            labelMapaAsientos.Location = new Point(145, 9);
            labelMapaAsientos.Name = "labelMapaAsientos";
            labelMapaAsientos.Size = new Size(87, 24);
            labelMapaAsientos.TabIndex = 8;
            labelMapaAsientos.Text = "Butacas";
            // 
            // registroReservas
            // 
            registroReservas.FullRowSelect = true;
            registroReservas.GridLines = true;
            registroReservas.Location = new Point(372, 45);
            registroReservas.Name = "registroReservas";
            registroReservas.Size = new Size(580, 413);
            registroReservas.TabIndex = 1;
            registroReservas.UseCompatibleStateImageBehavior = false;
            registroReservas.View = View.Details;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 484);
            Controls.Add(labelMapaAsientos);
            Controls.Add(labelRegistro);
            Controls.Add(btnGuardarReserva);
            Controls.Add(registroReservas);
            Controls.Add(mapaButacas);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reserva Butacas - Teatro Real";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel mapaButacas;
        private Button btnGuardarReserva;
        private Label labelRegistro;
        private Label labelMapaAsientos;
        private ListView registroReservas;
    }
}
