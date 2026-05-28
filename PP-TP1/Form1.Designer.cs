namespace PP_TP1
{
    partial class form1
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
            dgvPersonajes = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtID = new TextBox();
            txtNombre = new TextBox();
            chkActivo = new CheckBox();
            dtpFechaCreacion = new DateTimePicker();
            dtpFechaIngreso = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtAntiguedad = new TextBox();
            txtEdadIngreso = new TextBox();
            txtMisionesRestantes = new TextBox();
            numNivel = new NumericUpDown();
            numMisiones = new NumericUpDown();
            cmbClase = new ComboBox();
            btnLimpiar = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvPersonajes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNivel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMisiones).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // dgvPersonajes
            // 
            dgvPersonajes.BackgroundColor = Color.AntiqueWhite;
            dgvPersonajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonajes.GridColor = Color.AntiqueWhite;
            dgvPersonajes.Location = new Point(12, 124);
            dgvPersonajes.MultiSelect = false;
            dgvPersonajes.Name = "dgvPersonajes";
            dgvPersonajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonajes.Size = new Size(313, 552);
            dgvPersonajes.TabIndex = 0;
            dgvPersonajes.CellClick += dgvPersonajes_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(349, 171);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(349, 118);
            label2.Name = "label2";
            label2.Size = new Size(20, 15);
            label2.TabIndex = 2;
            label2.Text = "ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(348, 226);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 3;
            label3.Text = "Clase";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(350, 278);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 4;
            label4.Text = "Nivel";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(350, 322);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 5;
            label5.Text = "Misiones";
            // 
            // txtID
            // 
            txtID.BackColor = Color.AntiqueWhite;
            txtID.Location = new Point(349, 136);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(239, 23);
            txtID.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.AntiqueWhite;
            txtNombre.Location = new Point(349, 189);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(239, 23);
            txtNombre.TabIndex = 7;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkActivo.Location = new Point(350, 368);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(62, 19);
            chkActivo.TabIndex = 11;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // dtpFechaCreacion
            // 
            dtpFechaCreacion.CalendarMonthBackground = Color.AntiqueWhite;
            dtpFechaCreacion.Location = new Point(354, 408);
            dtpFechaCreacion.Name = "dtpFechaCreacion";
            dtpFechaCreacion.Size = new Size(226, 23);
            dtpFechaCreacion.TabIndex = 12;
            // 
            // dtpFechaIngreso
            // 
            dtpFechaIngreso.CalendarMonthBackground = Color.AntiqueWhite;
            dtpFechaIngreso.Location = new Point(354, 461);
            dtpFechaIngreso.Name = "dtpFechaIngreso";
            dtpFechaIngreso.Size = new Size(226, 23);
            dtpFechaIngreso.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(354, 390);
            label6.Name = "label6";
            label6.Size = new Size(106, 15);
            label6.TabIndex = 14;
            label6.Text = "Fecha de creación";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(354, 443);
            label7.Name = "label7";
            label7.Size = new Size(100, 15);
            label7.TabIndex = 15;
            label7.Text = "Fecha de ingreso";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.AntiqueWhite;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregar.Location = new Point(349, 499);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 16;
            btnAgregar.Text = "Confirmar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.AntiqueWhite;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnModificar.Location = new Point(430, 499);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(75, 23);
            btnModificar.TabIndex = 17;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.AntiqueWhite;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.Location = new Point(511, 499);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(353, 541);
            label8.Name = "label8";
            label8.Size = new Size(71, 15);
            label8.TabIndex = 19;
            label8.Text = "Antigüedad";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.Location = new Point(354, 635);
            label9.Name = "label9";
            label9.Size = new Size(113, 15);
            label9.TabIndex = 20;
            label9.Text = "Misiones Restantes";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(354, 590);
            label10.Name = "label10";
            label10.Size = new Size(95, 15);
            label10.TabIndex = 21;
            label10.Text = "Edad de Ingreso";
            // 
            // txtAntiguedad
            // 
            txtAntiguedad.BackColor = Color.AntiqueWhite;
            txtAntiguedad.Location = new Point(354, 564);
            txtAntiguedad.Name = "txtAntiguedad";
            txtAntiguedad.ReadOnly = true;
            txtAntiguedad.Size = new Size(239, 23);
            txtAntiguedad.TabIndex = 22;
            // 
            // txtEdadIngreso
            // 
            txtEdadIngreso.AcceptsReturn = true;
            txtEdadIngreso.AccessibleRole = AccessibleRole.None;
            txtEdadIngreso.BackColor = Color.AntiqueWhite;
            txtEdadIngreso.Location = new Point(354, 609);
            txtEdadIngreso.Name = "txtEdadIngreso";
            txtEdadIngreso.ReadOnly = true;
            txtEdadIngreso.Size = new Size(239, 23);
            txtEdadIngreso.TabIndex = 23;
            // 
            // txtMisionesRestantes
            // 
            txtMisionesRestantes.BackColor = Color.AntiqueWhite;
            txtMisionesRestantes.Location = new Point(354, 653);
            txtMisionesRestantes.Name = "txtMisionesRestantes";
            txtMisionesRestantes.ReadOnly = true;
            txtMisionesRestantes.Size = new Size(239, 23);
            txtMisionesRestantes.TabIndex = 24;
            // 
            // numNivel
            // 
            numNivel.BackColor = Color.AntiqueWhite;
            numNivel.Location = new Point(350, 296);
            numNivel.Name = "numNivel";
            numNivel.Size = new Size(120, 23);
            numNivel.TabIndex = 25;
            // 
            // numMisiones
            // 
            numMisiones.BackColor = Color.AntiqueWhite;
            numMisiones.Location = new Point(350, 340);
            numMisiones.Name = "numMisiones";
            numMisiones.Size = new Size(120, 23);
            numMisiones.TabIndex = 26;
            // 
            // cmbClase
            // 
            cmbClase.BackColor = Color.AntiqueWhite;
            cmbClase.FormattingEnabled = true;
            cmbClase.Location = new Point(350, 244);
            cmbClase.Name = "cmbClase";
            cmbClase.Size = new Size(239, 23);
            cmbClase.TabIndex = 27;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.AntiqueWhite;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(349, 87);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(240, 23);
            btnLimpiar.TabIndex = 28;
            btnLimpiar.Text = "Agregar nuevo personaje";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImage = Properties.Resources._40d4155b_0709_403b_8cdc_f6f36b2e775d;
            pictureBox2.Image = Properties.Resources._40d4155b_0709_403b_8cdc_f6f36b2e775d;
            pictureBox2.Location = new Point(12, -40);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(313, 226);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 29;
            pictureBox2.TabStop = false;
            // 
            // form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BurlyWood;
            ClientSize = new Size(632, 702);
            Controls.Add(btnLimpiar);
            Controls.Add(cmbClase);
            Controls.Add(numMisiones);
            Controls.Add(numNivel);
            Controls.Add(txtMisionesRestantes);
            Controls.Add(txtEdadIngreso);
            Controls.Add(txtAntiguedad);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dtpFechaIngreso);
            Controls.Add(dtpFechaCreacion);
            Controls.Add(chkActivo);
            Controls.Add(txtNombre);
            Controls.Add(txtID);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvPersonajes);
            Controls.Add(pictureBox2);
            Name = "form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPersonajes).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNivel).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMisiones).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPersonajes;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtID;
        private TextBox txtNombre;
        private CheckBox chkActivo;
        private DateTimePicker dtpFechaCreacion;
        private DateTimePicker dtpFechaIngreso;
        private Label label6;
        private Label label7;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtAntiguedad;
        private TextBox txtEdadIngreso;
        private TextBox txtMisionesRestantes;
        private NumericUpDown numNivel;
        private NumericUpDown numMisiones;
        private ComboBox cmbClase;
        private Button btnLimpiar;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}
