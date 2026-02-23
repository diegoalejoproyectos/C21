namespace C21.vistas
{
    partial class importar_menu
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_1 = new Label();
            Seleccionar = new Button();
            button2 = new Button();
            label2 = new Label();
            panel1 = new Panel();
            button3 = new Button();
            button1 = new Button();
            label1 = new Label();
            btn_llevar_Datos_matriz = new Button();
            btn_llevar_datos_extracto = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            dtgv_extracto = new DataGridView();
            panel3 = new Panel();
            dtgv_matriz = new DataGridView();
            btn_ver_error = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgv_extracto).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgv_matriz).BeginInit();
            SuspendLayout();
            // 
            // lbl_1
            // 
            lbl_1.AutoSize = true;
            lbl_1.Location = new Point(31, 63);
            lbl_1.Name = "lbl_1";
            lbl_1.Size = new Size(138, 20);
            lbl_1.TabIndex = 0;
            lbl_1.Text = "IMPORTAR MATRIZ:";
            // 
            // Seleccionar
            // 
            Seleccionar.Location = new Point(169, 58);
            Seleccionar.Name = "Seleccionar";
            Seleccionar.Size = new Size(142, 29);
            Seleccionar.TabIndex = 1;
            Seleccionar.Text = "Seleccionar Matriz";
            Seleccionar.UseVisualStyleBackColor = true;
            Seleccionar.Click += Seleccionar_matriz;
            // 
            // button2
            // 
            button2.Location = new Point(759, 58);
            button2.Name = "button2";
            button2.Size = new Size(155, 29);
            button2.TabIndex = 4;
            button2.Text = "Seleccionar Extracto";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Seleccionar_extracto;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(607, 65);
            label2.Name = "label2";
            label2.Size = new Size(157, 20);
            label2.TabIndex = 3;
            label2.Text = "IMPORTAR EXTRACTO:";
            // 
            // panel1
            // 
            panel1.Controls.Add(btn_ver_error);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lbl_1);
            panel1.Controls.Add(btn_llevar_Datos_matriz);
            panel1.Controls.Add(Seleccionar);
            panel1.Controls.Add(btn_llevar_datos_extracto);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1201, 95);
            panel1.TabIndex = 6;
            // 
            // button3
            // 
            button3.Location = new Point(1042, 58);
            button3.Name = "button3";
            button3.Size = new Size(73, 29);
            button3.TabIndex = 7;
            button3.Text = "Revertir Imp.";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(465, 58);
            button1.Name = "button1";
            button1.Size = new Size(90, 29);
            button1.TabIndex = 7;
            button1.Text = "Revertir Imp.";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(353, 15);
            label1.Name = "label1";
            label1.Size = new Size(508, 38);
            label1.TabIndex = 6;
            label1.Text = "REGISTRO DE IMPORTACION DE DATOS";
            // 
            // btn_llevar_Datos_matriz
            // 
            btn_llevar_Datos_matriz.Location = new Point(317, 58);
            btn_llevar_Datos_matriz.Name = "btn_llevar_Datos_matriz";
            btn_llevar_Datos_matriz.Size = new Size(142, 29);
            btn_llevar_Datos_matriz.TabIndex = 1;
            btn_llevar_Datos_matriz.Text = "Exportar a la BD";
            btn_llevar_Datos_matriz.UseVisualStyleBackColor = true;
            btn_llevar_Datos_matriz.Click += btn_llevar_Datos_matriz_Click;
            // 
            // btn_llevar_datos_extracto
            // 
            btn_llevar_datos_extracto.Location = new Point(915, 58);
            btn_llevar_datos_extracto.Name = "btn_llevar_datos_extracto";
            btn_llevar_datos_extracto.Size = new Size(125, 29);
            btn_llevar_datos_extracto.TabIndex = 4;
            btn_llevar_datos_extracto.Text = "Exportar a la BD";
            btn_llevar_datos_extracto.UseVisualStyleBackColor = true;
            btn_llevar_datos_extracto.Click += btn_llevar_datos_extracto_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 95);
            panel2.Name = "panel2";
            panel2.Size = new Size(1201, 629);
            panel2.TabIndex = 7;
            // 
            // panel4
            // 
            panel4.Controls.Add(dtgv_extracto);
            panel4.Dock = DockStyle.Right;
            panel4.Location = new Point(599, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(602, 629);
            panel4.TabIndex = 1;
            // 
            // dtgv_extracto
            // 
            dtgv_extracto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgv_extracto.Dock = DockStyle.Fill;
            dtgv_extracto.Location = new Point(0, 0);
            dtgv_extracto.Name = "dtgv_extracto";
            dtgv_extracto.RowHeadersWidth = 51;
            dtgv_extracto.Size = new Size(602, 629);
            dtgv_extracto.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(dtgv_matriz);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(600, 629);
            panel3.TabIndex = 0;
            // 
            // dtgv_matriz
            // 
            dtgv_matriz.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgv_matriz.Dock = DockStyle.Fill;
            dtgv_matriz.Location = new Point(0, 0);
            dtgv_matriz.Name = "dtgv_matriz";
            dtgv_matriz.RowHeadersWidth = 51;
            dtgv_matriz.Size = new Size(600, 629);
            dtgv_matriz.TabIndex = 0;
            // 
            // btn_ver_error
            // 
            btn_ver_error.Location = new Point(1121, 58);
            btn_ver_error.Name = "btn_ver_error";
            btn_ver_error.Size = new Size(77, 29);
            btn_ver_error.TabIndex = 8;
            btn_ver_error.Text = "Ver Error";
            btn_ver_error.UseVisualStyleBackColor = true;
            btn_ver_error.Click += btn_ver_error_Click;
            // 
            // importar_menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "importar_menu";
            Size = new Size(1201, 724);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgv_extracto).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgv_matriz).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_1;
        private Button Seleccionar;
        private Button button2;
        private Label label2;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
        private DataGridView dtgv_extracto;
        private DataGridView dtgv_matriz;
        private Button btn_llevar_Datos_matriz;
        private Button btn_llevar_datos_extracto;
        private Button button3;
        private Button button1;
        private Button btn_ver_error;
    }
}
