namespace MiembrosAfi
{
    partial class frAfiliados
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            msMenu = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            opconesToolStripMenuItem = new ToolStripMenuItem();
            importarToolStripMenuItem = new ToolStripMenuItem();
            reiniciarToolStripMenuItem = new ToolStripMenuItem();
            ofAbrir = new OpenFileDialog();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Estatus = new DataGridViewTextBoxColumn();
            Entidad = new DataGridViewTextBoxColumn();
            Municipio = new DataGridViewTextBoxColumn();
            Fecha_Afiliacion = new DataGridViewTextBoxColumn();
            tbEstado = new TextBox();
            cbMunicipio = new ComboBox();
            tbCanAfiliados = new TextBox();
            dtFechaInicio = new DateTimePicker();
            dtFechafin = new DateTimePicker();
            cbFecha = new CheckBox();
            msMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F);
            label1.Location = new Point(53, 56);
            label1.Name = "label1";
            label1.Size = new Size(54, 19);
            label1.TabIndex = 0;
            label1.Text = "Estado:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F);
            label2.Location = new Point(271, 56);
            label2.Name = "label2";
            label2.Size = new Size(72, 19);
            label2.TabIndex = 1;
            label2.Text = "Municipio:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F);
            label3.Location = new Point(92, 99);
            label3.Name = "label3";
            label3.Size = new Size(163, 19);
            label3.TabIndex = 2;
            label3.Text = "Cantidad de los Afiliados:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F);
            label4.Location = new Point(79, 301);
            label4.Name = "label4";
            label4.Size = new Size(83, 19);
            label4.TabIndex = 3;
            label4.Text = "Fecha Inicio";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F);
            label5.Location = new Point(383, 300);
            label5.Name = "label5";
            label5.Size = new Size(69, 19);
            label5.TabIndex = 4;
            label5.Text = "Fecha Fin";
            // 
            // msMenu
            // 
            msMenu.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, opconesToolStripMenuItem });
            msMenu.Location = new Point(0, 0);
            msMenu.Name = "msMenu";
            msMenu.Size = new Size(714, 24);
            msMenu.TabIndex = 5;
            msMenu.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(60, 20);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(180, 22);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // opconesToolStripMenuItem
            // 
            opconesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { importarToolStripMenuItem, reiniciarToolStripMenuItem });
            opconesToolStripMenuItem.Name = "opconesToolStripMenuItem";
            opconesToolStripMenuItem.Size = new Size(69, 20);
            opconesToolStripMenuItem.Text = "Opciones";
            // 
            // importarToolStripMenuItem
            // 
            importarToolStripMenuItem.Name = "importarToolStripMenuItem";
            importarToolStripMenuItem.Size = new Size(180, 22);
            importarToolStripMenuItem.Text = "Importar";
            importarToolStripMenuItem.Click += importarToolStripMenuItem_Click;
            // 
            // reiniciarToolStripMenuItem
            // 
            reiniciarToolStripMenuItem.Name = "reiniciarToolStripMenuItem";
            reiniciarToolStripMenuItem.Size = new Size(180, 22);
            reiniciarToolStripMenuItem.Text = "Reiniciar";
            // 
            // ofAbrir
            // 
            ofAbrir.FileName = "openFileDialog1";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Nombre, Estatus, Entidad, Municipio, Fecha_Afiliacion });
            dataGridView1.Location = new Point(12, 128);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(694, 150);
            dataGridView1.TabIndex = 6;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.Width = 150;
            // 
            // Estatus
            // 
            Estatus.HeaderText = "Estatus";
            Estatus.Name = "Estatus";
            // 
            // Entidad
            // 
            Entidad.HeaderText = "Entidad";
            Entidad.Name = "Entidad";
            // 
            // Municipio
            // 
            Municipio.HeaderText = "Municipio";
            Municipio.Name = "Municipio";
            // 
            // Fecha_Afiliacion
            // 
            Fecha_Afiliacion.HeaderText = "Fecha Afiliacion";
            Fecha_Afiliacion.Name = "Fecha_Afiliacion";
            // 
            // tbEstado
            // 
            tbEstado.Location = new Point(132, 52);
            tbEstado.Name = "tbEstado";
            tbEstado.Size = new Size(100, 23);
            tbEstado.TabIndex = 7;
            // 
            // cbMunicipio
            // 
            cbMunicipio.FormattingEnabled = true;
            cbMunicipio.Location = new Point(364, 52);
            cbMunicipio.Name = "cbMunicipio";
            cbMunicipio.Size = new Size(121, 23);
            cbMunicipio.TabIndex = 8;
            // 
            // tbCanAfiliados
            // 
            tbCanAfiliados.Location = new Point(271, 99);
            tbCanAfiliados.Name = "tbCanAfiliados";
            tbCanAfiliados.Size = new Size(100, 23);
            tbCanAfiliados.TabIndex = 9;
            // 
            // dtFechaInicio
            // 
            dtFechaInicio.Location = new Point(23, 336);
            dtFechaInicio.Name = "dtFechaInicio";
            dtFechaInicio.Size = new Size(200, 23);
            dtFechaInicio.TabIndex = 10;
            // 
            // dtFechafin
            // 
            dtFechafin.Location = new Point(320, 336);
            dtFechafin.Name = "dtFechafin";
            dtFechafin.Size = new Size(200, 23);
            dtFechafin.TabIndex = 11;
            // 
            // cbFecha
            // 
            cbFecha.AutoSize = true;
            cbFecha.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbFecha.Location = new Point(233, 300);
            cbFecha.Name = "cbFecha";
            cbFecha.Size = new Size(71, 23);
            cbFecha.TabIndex = 12;
            cbFecha.Text = "Fechas";
            cbFecha.UseVisualStyleBackColor = true;
            // 
            // frAfiliados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 450);
            Controls.Add(cbFecha);
            Controls.Add(dtFechafin);
            Controls.Add(dtFechaInicio);
            Controls.Add(tbCanAfiliados);
            Controls.Add(cbMunicipio);
            Controls.Add(tbEstado);
            Controls.Add(dataGridView1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(msMenu);
            MainMenuStrip = msMenu;
            Name = "frAfiliados";
            Text = "Afiliados";
            msMenu.ResumeLayout(false);
            msMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private MenuStrip msMenu;
        private OpenFileDialog ofAbrir;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Estatus;
        private DataGridViewTextBoxColumn Entidad;
        private DataGridViewTextBoxColumn Municipio;
        private DataGridViewTextBoxColumn Fecha_Afiliacion;
        private TextBox tbEstado;
        private ComboBox cbMunicipio;
        private TextBox tbCanAfiliados;
        private DateTimePicker dtFechaInicio;
        private DateTimePicker dtFechafin;
        private CheckBox cbFecha;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem opconesToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem importarToolStripMenuItem;
        private ToolStripMenuItem reiniciarToolStripMenuItem;
    }
}
