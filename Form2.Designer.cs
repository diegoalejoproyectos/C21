namespace WinFormsApp1
{
    partial class Form2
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
            MenuVertical = new Panel();
            btn_desconciliaciones = new Button();
            button2 = new Button();
            btn_c21 = new Button();
            btnInicio = new Button();
            label1 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label3 = new Label();
            label4 = new Label();
            BarraTitulo = new Panel();
            btnSlide = new PictureBox();
            panelContenedor = new Panel();
            MenuVertical.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            BarraTitulo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnSlide).BeginInit();
            SuspendLayout();
            // 
            // MenuVertical
            // 
            MenuVertical.BackColor = Color.FromArgb(0, 122, 204);
            MenuVertical.Controls.Add(btn_desconciliaciones);
            MenuVertical.Controls.Add(button2);
            MenuVertical.Controls.Add(btn_c21);
            MenuVertical.Controls.Add(btnInicio);
            MenuVertical.Controls.Add(label1);
            MenuVertical.Controls.Add(label2);
            MenuVertical.Controls.Add(pictureBox1);
            MenuVertical.Controls.Add(label3);
            MenuVertical.Controls.Add(label4);
            MenuVertical.Dock = DockStyle.Left;
            MenuVertical.Location = new Point(0, 0);
            MenuVertical.Margin = new Padding(3, 4, 3, 4);
            MenuVertical.Name = "MenuVertical";
            MenuVertical.Size = new Size(55, 815);
            MenuVertical.TabIndex = 0;
            // 
            // btn_desconciliaciones
            // 
            btn_desconciliaciones.FlatAppearance.BorderSize = 0;
            btn_desconciliaciones.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 48);
            btn_desconciliaciones.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btn_desconciliaciones.FlatStyle = FlatStyle.Flat;
            btn_desconciliaciones.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_desconciliaciones.ForeColor = SystemColors.ButtonHighlight;
            btn_desconciliaciones.Image = C21.Properties.Resources.Drag_Reorder;
            btn_desconciliaciones.ImageAlign = ContentAlignment.MiddleLeft;
            btn_desconciliaciones.Location = new Point(3, 340);
            btn_desconciliaciones.Margin = new Padding(3, 4, 3, 4);
            btn_desconciliaciones.Name = "btn_desconciliaciones";
            btn_desconciliaciones.Size = new Size(280, 60);
            btn_desconciliaciones.TabIndex = 7;
            btn_desconciliaciones.Text = "   Desconciliaciones";
            btn_desconciliaciones.TextAlign = ContentAlignment.MiddleRight;
            btn_desconciliaciones.UseVisualStyleBackColor = true;
            btn_desconciliaciones.Click += btn_desconciliaciones_Click;
            // 
            // button2
            // 
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 48);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Image = C21.Properties.Resources.Artboard_3back3;
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.Location = new Point(2, 419);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(280, 60);
            button2.TabIndex = 6;
            button2.Text = "IMPORTAR DATOS";
            button2.TextAlign = ContentAlignment.MiddleRight;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btn_c21
            // 
            btn_c21.FlatAppearance.BorderSize = 0;
            btn_c21.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 48);
            btn_c21.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btn_c21.FlatStyle = FlatStyle.Flat;
            btn_c21.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_c21.ForeColor = SystemColors.ButtonHighlight;
            btn_c21.Image = C21.Properties.Resources.Artboard_13procesos;
            btn_c21.ImageAlign = ContentAlignment.MiddleLeft;
            btn_c21.Location = new Point(-1, 263);
            btn_c21.Margin = new Padding(3, 4, 3, 4);
            btn_c21.Name = "btn_c21";
            btn_c21.Size = new Size(280, 60);
            btn_c21.TabIndex = 5;
            btn_c21.Text = "C-21";
            btn_c21.UseVisualStyleBackColor = true;
            btn_c21.Click += btn_c21_Click;
            // 
            // btnInicio
            // 
            btnInicio.FlatAppearance.BorderSize = 0;
            btnInicio.FlatAppearance.MouseDownBackColor = Color.FromArgb(45, 45, 48);
            btnInicio.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 45, 48);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Century Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInicio.ForeColor = SystemColors.ButtonHighlight;
            btnInicio.Image = C21.Properties.Resources.Artboard_5menu;
            btnInicio.ImageAlign = ContentAlignment.MiddleLeft;
            btnInicio.Location = new Point(0, 195);
            btnInicio.Margin = new Padding(3, 4, 3, 4);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(280, 60);
            btnInicio.TabIndex = 4;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(101, 0);
            label1.Name = "label1";
            label1.Size = new Size(80, 27);
            label1.TabIndex = 1;
            label1.Text = "Analisis";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(145, 20);
            label2.Name = "label2";
            label2.Size = new Size(71, 27);
            label2.TabIndex = 2;
            label2.Text = "Diseño";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = C21.Properties.Resources.ChatGPT_Image_7_ago_2025__09_26_08;
            pictureBox1.Location = new Point(-21, -15);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(114, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(186, 40);
            label3.Name = "label3";
            label3.Size = new Size(105, 27);
            label3.TabIndex = 2;
            label3.Text = "Desarrollo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(161, 41);
            label4.Name = "label4";
            label4.Size = new Size(24, 27);
            label4.TabIndex = 3;
            label4.Text = "&&";
            // 
            // BarraTitulo
            // 
            BarraTitulo.Controls.Add(btnSlide);
            BarraTitulo.Dock = DockStyle.Top;
            BarraTitulo.Location = new Point(55, 0);
            BarraTitulo.Margin = new Padding(3, 4, 3, 4);
            BarraTitulo.Name = "BarraTitulo";
            BarraTitulo.Size = new Size(1412, 67);
            BarraTitulo.TabIndex = 1;
            BarraTitulo.MouseDown += BarraTitulo_MouseDown;
            // 
            // btnSlide
            // 
            btnSlide.Image = C21.Properties.Resources.burger_bar;
            btnSlide.Location = new Point(7, 12);
            btnSlide.Margin = new Padding(3, 4, 3, 4);
            btnSlide.Name = "btnSlide";
            btnSlide.Size = new Size(40, 47);
            btnSlide.SizeMode = PictureBoxSizeMode.StretchImage;
            btnSlide.TabIndex = 0;
            btnSlide.TabStop = false;
            btnSlide.Click += btnSlide_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.AutoScroll = true;
            panelContenedor.AutoSize = true;
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(55, 67);
            panelContenedor.Margin = new Padding(3, 4, 3, 4);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(1412, 748);
            panelContenedor.TabIndex = 2;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1467, 815);
            Controls.Add(panelContenedor);
            Controls.Add(BarraTitulo);
            Controls.Add(MenuVertical);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GENERADOR DE C-21";
            Load += Form2_Load;
            MenuVertical.ResumeLayout(false);
            MenuVertical.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            BarraTitulo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)btnSlide).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel MenuVertical;
        private Panel BarraTitulo;
        private PictureBox btnSlide;
        private Panel panelContenedor;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label4;
        private Label label2;
        private Label label3;
        private Button btnInicio;
        private Button btn_desconciliaciones;
        private Button button2;
        private Button btn_c21;
    }
}