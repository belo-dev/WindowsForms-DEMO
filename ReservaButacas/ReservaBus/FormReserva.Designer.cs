namespace ReservaBus
{
    partial class FormReserva
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReserva));
            labelTitulo = new Label();
            labelButacas = new Label();
            labelNombre = new Label();
            textBoxNombre = new TextBox();
            btnGuardar = new Button();
            printDialog1 = new PrintDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            labelNumeroButaca = new Label();
            SuspendLayout();
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Arial Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitulo.ForeColor = SystemColors.WindowFrame;
            labelTitulo.Location = new Point(76, 27);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(307, 38);
            labelTitulo.TabIndex = 0;
            labelTitulo.Text = "Datos de la reserva";
            // 
            // labelButacas
            // 
            labelButacas.AutoSize = true;
            labelButacas.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelButacas.Location = new Point(35, 122);
            labelButacas.Name = "labelButacas";
            labelButacas.Size = new Size(196, 24);
            labelButacas.TabIndex = 2;
            labelButacas.Text = "Butacas a reservar:";
            // 
            // labelNombre
            // 
            labelNombre.AutoSize = true;
            labelNombre.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNombre.Location = new Point(35, 197);
            labelNombre.Name = "labelNombre";
            labelNombre.Size = new Size(88, 24);
            labelNombre.TabIndex = 3;
            labelNombre.Text = "Nombre:";
            // 
            // textBoxNombre
            // 
            textBoxNombre.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxNombre.Location = new Point(35, 226);
            textBoxNombre.Name = "textBoxNombre";
            textBoxNombre.Size = new Size(384, 21);
            textBoxNombre.TabIndex = 9;
            textBoxNombre.KeyPress += nombre_KeyPress;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(255, 255, 128);
            btnGuardar.FlatStyle = FlatStyle.Popup;
            btnGuardar.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(167, 300);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(124, 39);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += Guardar_Click;
            // 
            // printDialog1
            // 
            printDialog1.Document = printDocument1;
            printDialog1.UseEXDialog = true;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // labelNumeroButaca
            // 
            labelNumeroButaca.AutoSize = true;
            labelNumeroButaca.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelNumeroButaca.Location = new Point(35, 148);
            labelNumeroButaca.Name = "labelNumeroButaca";
            labelNumeroButaca.Size = new Size(157, 18);
            labelNumeroButaca.TabIndex = 12;
            labelNumeroButaca.Text = "Asientos Reservados";
            // 
            // FormReserva
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 361);
            Controls.Add(labelNumeroButaca);
            Controls.Add(btnGuardar);
            Controls.Add(textBoxNombre);
            Controls.Add(labelNombre);
            Controls.Add(labelButacas);
            Controls.Add(labelTitulo);
            Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormReserva";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Confirmar reserva";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitulo;
        private Label labelButacas;
        private Label labelNombre;
        private TextBox textBoxNombre;
        private Button btnGuardar;
        private PrintDialog printDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private Label labelNumeroButaca;
    }
}