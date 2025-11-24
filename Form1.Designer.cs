namespace WinFormsApp1.Forms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpieza de recursos usados.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            btnBackup = new Button();
            txtDesde = new TextBox();
            txtHasta = new TextBox();
            btn_multiples = new Button();
            label1 = new Label();
            button1 = new Button();
            txtErrores = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            panel1 = new Panel();
            button5 = new Button();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            materialTabControl12 = new MaterialSkin.Controls.MaterialTabControl();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            txt_busqueda = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            dateTimePicker2 = new DateTimePicker();
            button2 = new Button();
            dateTimePicker1 = new DateTimePicker();
            button6 = new Button();
            button4 = new Button();
            button3 = new Button();
            BTN_DESCONCILIACIONES = new Button();
            label3 = new Label();
            label7 = new Label();
            label2 = new Label();
            label6 = new Label();
            tabPage2 = new TabPage();
            panel5 = new Panel();
            panel7 = new Panel();
            panel9 = new Panel();
            dataGridView2 = new DataGridView();
            panel8 = new Panel();
            ltb_desconciliaciones = new ListBox();
            panel6 = new Panel();
            panel10 = new Panel();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            textBox7 = new TextBox();
            textBox6 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            materialMultiLineTextBox2 = new MaterialSkin.Controls.MaterialMultiLineTextBox();
            dateTimePicker3 = new DateTimePicker();
            button7 = new Button();
            dateTimePicker4 = new DateTimePicker();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            materialTabControl12.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            tabPage2.SuspendLayout();
            panel5.SuspendLayout();
            panel7.SuspendLayout();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            panel8.SuspendLayout();
            panel6.SuspendLayout();
            panel10.SuspendLayout();
            SuspendLayout();
            // 
            // btnBackup
            // 
            btnBackup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnBackup.Location = new Point(598, 2);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(112, 24);
            btnBackup.TabIndex = 2;
            btnBackup.Text = "Guardar Backup";
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // txtDesde
            // 
            txtDesde.Location = new Point(370, 7);
            txtDesde.Name = "txtDesde";
            txtDesde.Size = new Size(100, 27);
            txtDesde.TabIndex = 3;
            // 
            // txtHasta
            // 
            txtHasta.Location = new Point(527, 8);
            txtHasta.Name = "txtHasta";
            txtHasta.Size = new Size(121, 27);
            txtHasta.TabIndex = 4;
            // 
            // btn_multiples
            // 
            btn_multiples.BackColor = SystemColors.ControlLight;
            btn_multiples.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_multiples.ImageAlign = ContentAlignment.TopLeft;
            btn_multiples.Location = new Point(662, 13);
            btn_multiples.Name = "btn_multiples";
            btn_multiples.Size = new Size(196, 23);
            btn_multiples.TabIndex = 1;
            btn_multiples.Text = "EXPORTAR PDF";
            btn_multiples.UseVisualStyleBackColor = false;
            btn_multiples.Click += btn_varios_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(26, 12);
            label1.Name = "label1";
            label1.Size = new Size(223, 30);
            label1.TabIndex = 10;
            label1.Text = "GENERADOR DE C-21";
            // 
            // button1
            // 
            button1.Location = new Point(598, 29);
            button1.Name = "button1";
            button1.Size = new Size(112, 23);
            button1.TabIndex = 11;
            button1.Text = "CARGAR EXCEL";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtErrores
            // 
            txtErrores.BackColor = Color.FromArgb(255, 255, 255);
            txtErrores.BorderStyle = BorderStyle.None;
            txtErrores.Depth = 0;
            txtErrores.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtErrores.ForeColor = Color.FromArgb(222, 0, 0, 0);
            txtErrores.Location = new Point(7, 6);
            txtErrores.MouseState = MaterialSkin.MouseState.HOVER;
            txtErrores.Name = "txtErrores";
            txtErrores.Size = new Size(585, 46);
            txtErrores.TabIndex = 12;
            txtErrores.Text = "";
            // 
            // panel1
            // 
            panel1.Controls.Add(button5);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtHasta);
            panel1.Controls.Add(txtDesde);
            panel1.Controls.Add(btn_multiples);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1080, 51);
            panel1.TabIndex = 13;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ControlLight;
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ImageAlign = ContentAlignment.TopLeft;
            button5.Location = new Point(872, 13);
            button5.Name = "button5";
            button5.Size = new Size(196, 23);
            button5.TabIndex = 12;
            button5.Text = "EXPORTAR XLS";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = C21.Properties.Resources.printing;
            pictureBox1.Location = new Point(671, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(19, 18);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(476, 10);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 9;
            label5.Text = "hasta el ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(267, 10);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 8;
            label4.Text = "Generar desde el:";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtErrores);
            panel2.Controls.Add(btnBackup);
            panel2.Controls.Add(button1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 555);
            panel2.Name = "panel2";
            panel2.Size = new Size(1080, 56);
            panel2.TabIndex = 14;
            // 
            // panel3
            // 
            panel3.Controls.Add(materialTabControl12);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 51);
            panel3.Name = "panel3";
            panel3.Size = new Size(1080, 504);
            panel3.TabIndex = 15;
            // 
            // materialTabControl12
            // 
            materialTabControl12.Controls.Add(tabPage1);
            materialTabControl12.Controls.Add(tabPage2);
            materialTabControl12.Depth = 0;
            materialTabControl12.Dock = DockStyle.Fill;
            materialTabControl12.Location = new Point(0, 0);
            materialTabControl12.MouseState = MaterialSkin.MouseState.HOVER;
            materialTabControl12.Multiline = true;
            materialTabControl12.Name = "materialTabControl12";
            materialTabControl12.SelectedIndex = 0;
            materialTabControl12.Size = new Size(1080, 504);
            materialTabControl12.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(panel4);
            tabPage1.Controls.Add(label6);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1072, 471);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "CAMBIO DE C-21";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 47);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1066, 421);
            dataGridView1.TabIndex = 14;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel4
            // 
            panel4.Controls.Add(txt_busqueda);
            panel4.Controls.Add(dateTimePicker2);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(dateTimePicker1);
            panel4.Controls.Add(button6);
            panel4.Controls.Add(button4);
            panel4.Controls.Add(button3);
            panel4.Controls.Add(BTN_DESCONCILIACIONES);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(label2);
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(1066, 44);
            panel4.TabIndex = 17;
            // 
            // txt_busqueda
            // 
            txt_busqueda.BackColor = Color.FromArgb(255, 255, 255);
            txt_busqueda.BorderStyle = BorderStyle.None;
            txt_busqueda.Depth = 0;
            txt_busqueda.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txt_busqueda.ForeColor = Color.FromArgb(222, 0, 0, 0);
            txt_busqueda.Location = new Point(55, 11);
            txt_busqueda.MouseState = MaterialSkin.MouseState.HOVER;
            txt_busqueda.Name = "txt_busqueda";
            txt_busqueda.Size = new Size(181, 25);
            txt_busqueda.TabIndex = 13;
            txt_busqueda.Text = "";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(439, 11);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(79, 27);
            dateTimePicker2.TabIndex = 16;
            // 
            // button2
            // 
            button2.Location = new Point(649, 9);
            button2.Name = "button2";
            button2.Size = new Size(98, 25);
            button2.TabIndex = 3;
            button2.Text = "IMPRIMIR";
            button2.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(313, 11);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(79, 27);
            dateTimePicker1.TabIndex = 15;
            // 
            // button6
            // 
            button6.Location = new Point(530, 9);
            button6.Name = "button6";
            button6.Size = new Size(98, 25);
            button6.TabIndex = 3;
            button6.Text = "BUSCAR";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.Location = new Point(857, 9);
            button4.Name = "button4";
            button4.Size = new Size(98, 25);
            button4.TabIndex = 4;
            button4.Text = "GUARDAR";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(753, 9);
            button3.Name = "button3";
            button3.Size = new Size(98, 25);
            button3.TabIndex = 4;
            button3.Text = "ELIMINAR";
            button3.UseVisualStyleBackColor = true;
            // 
            // BTN_DESCONCILIACIONES
            // 
            BTN_DESCONCILIACIONES.Location = new Point(961, 9);
            BTN_DESCONCILIACIONES.Name = "BTN_DESCONCILIACIONES";
            BTN_DESCONCILIACIONES.Size = new Size(98, 25);
            BTN_DESCONCILIACIONES.TabIndex = 4;
            BTN_DESCONCILIACIONES.Text = "EDTAR DATOS";
            BTN_DESCONCILIACIONES.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(398, 16);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 9;
            label3.Text = "hasta";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(11, 14);
            label7.Name = "label7";
            label7.Size = new Size(55, 20);
            label7.TabIndex = 8;
            label7.Text = "Buscar:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(257, 16);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 8;
            label2.Text = "desde";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(489, -52);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 9;
            label6.Text = "hasta";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(panel5);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1072, 471);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "DESCOCILIACIONES";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.Controls.Add(panel7);
            panel5.Controls.Add(panel6);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(3, 3);
            panel5.Name = "panel5";
            panel5.Size = new Size(1066, 465);
            panel5.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.Controls.Add(panel9);
            panel7.Controls.Add(panel8);
            panel7.Dock = DockStyle.Fill;
            panel7.Location = new Point(0, 164);
            panel7.Name = "panel7";
            panel7.Size = new Size(1066, 301);
            panel7.TabIndex = 1;
            // 
            // panel9
            // 
            panel9.Controls.Add(dataGridView2);
            panel9.Dock = DockStyle.Fill;
            panel9.Location = new Point(173, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(893, 301);
            panel9.TabIndex = 3;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(893, 301);
            dataGridView2.TabIndex = 0;
            // 
            // panel8
            // 
            panel8.Controls.Add(ltb_desconciliaciones);
            panel8.Dock = DockStyle.Left;
            panel8.Location = new Point(0, 0);
            panel8.Name = "panel8";
            panel8.Size = new Size(173, 301);
            panel8.TabIndex = 2;
            // 
            // ltb_desconciliaciones
            // 
            ltb_desconciliaciones.Dock = DockStyle.Fill;
            ltb_desconciliaciones.FormattingEnabled = true;
            ltb_desconciliaciones.Location = new Point(0, 0);
            ltb_desconciliaciones.Name = "ltb_desconciliaciones";
            ltb_desconciliaciones.Size = new Size(173, 301);
            ltb_desconciliaciones.TabIndex = 1;
            // 
            // panel6
            // 
            panel6.Controls.Add(panel10);
            panel6.Controls.Add(materialMultiLineTextBox2);
            panel6.Controls.Add(dateTimePicker3);
            panel6.Controls.Add(button7);
            panel6.Controls.Add(dateTimePicker4);
            panel6.Controls.Add(button8);
            panel6.Controls.Add(button9);
            panel6.Controls.Add(button10);
            panel6.Controls.Add(button11);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(label10);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(1066, 164);
            panel6.TabIndex = 0;
            // 
            // panel10
            // 
            panel10.Controls.Add(label17);
            panel10.Controls.Add(label16);
            panel10.Controls.Add(label15);
            panel10.Controls.Add(label14);
            panel10.Controls.Add(label13);
            panel10.Controls.Add(label12);
            panel10.Controls.Add(label11);
            panel10.Controls.Add(textBox7);
            panel10.Controls.Add(textBox6);
            panel10.Controls.Add(textBox5);
            panel10.Controls.Add(textBox4);
            panel10.Controls.Add(textBox3);
            panel10.Controls.Add(textBox2);
            panel10.Controls.Add(textBox1);
            panel10.Dock = DockStyle.Bottom;
            panel10.Location = new Point(0, 43);
            panel10.Name = "panel10";
            panel10.Size = new Size(1066, 121);
            panel10.TabIndex = 28;
            // 
            // label17
            // 
            label17.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label17.AutoSize = true;
            label17.Location = new Point(728, 32);
            label17.Name = "label17";
            label17.Size = new Size(49, 20);
            label17.TabIndex = 30;
            label17.Text = "desde";
            // 
            // label16
            // 
            label16.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label16.AutoSize = true;
            label16.Location = new Point(167, 82);
            label16.Name = "label16";
            label16.Size = new Size(100, 20);
            label16.TabIndex = 29;
            label16.Text = "Nro FACTURA";
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label15.AutoSize = true;
            label15.Location = new Point(363, 27);
            label15.Name = "label15";
            label15.Size = new Size(49, 20);
            label15.TabIndex = 28;
            label15.Text = "desde";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Location = new Point(363, 82);
            label14.Name = "label14";
            label14.Size = new Size(49, 20);
            label14.TabIndex = 27;
            label14.Text = "desde";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Location = new Point(531, 32);
            label13.Name = "label13";
            label13.Size = new Size(49, 20);
            label13.TabIndex = 26;
            label13.Text = "desde";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Location = new Point(531, 74);
            label12.Name = "label12";
            label12.Size = new Size(49, 20);
            label12.TabIndex = 25;
            label12.Text = "desde";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Location = new Point(155, 32);
            label11.Name = "label11";
            label11.Size = new Size(72, 20);
            label11.TabIndex = 24;
            label11.Text = "Nro C-21:";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(603, 74);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(100, 27);
            textBox7.TabIndex = 6;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(787, 24);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 27);
            textBox6.TabIndex = 5;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(603, 24);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 27);
            textBox5.TabIndex = 4;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(407, 74);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 27);
            textBox4.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(407, 24);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(234, 74);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(234, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 27);
            textBox1.TabIndex = 0;
            // 
            // materialMultiLineTextBox2
            // 
            materialMultiLineTextBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            materialMultiLineTextBox2.BackColor = Color.FromArgb(255, 255, 255);
            materialMultiLineTextBox2.BorderStyle = BorderStyle.None;
            materialMultiLineTextBox2.Depth = 0;
            materialMultiLineTextBox2.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialMultiLineTextBox2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialMultiLineTextBox2.Location = new Point(56, 12);
            materialMultiLineTextBox2.MouseState = MaterialSkin.MouseState.HOVER;
            materialMultiLineTextBox2.Name = "materialMultiLineTextBox2";
            materialMultiLineTextBox2.Size = new Size(181, 25);
            materialMultiLineTextBox2.TabIndex = 25;
            materialMultiLineTextBox2.Text = "";
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateTimePicker3.Format = DateTimePickerFormat.Short;
            dateTimePicker3.Location = new Point(440, 12);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(79, 27);
            dateTimePicker3.TabIndex = 27;
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button7.Location = new Point(650, 10);
            button7.Name = "button7";
            button7.Size = new Size(98, 25);
            button7.TabIndex = 17;
            button7.Text = "IMPRIMIR";
            button7.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker4
            // 
            dateTimePicker4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateTimePicker4.Format = DateTimePickerFormat.Short;
            dateTimePicker4.Location = new Point(314, 12);
            dateTimePicker4.Name = "dateTimePicker4";
            dateTimePicker4.Size = new Size(79, 27);
            dateTimePicker4.TabIndex = 26;
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button8.Location = new Point(531, 10);
            button8.Name = "button8";
            button8.Size = new Size(98, 25);
            button8.TabIndex = 18;
            button8.Text = "BUSCAR";
            button8.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button9.Location = new Point(858, 10);
            button9.Name = "button9";
            button9.Size = new Size(98, 25);
            button9.TabIndex = 19;
            button9.Text = "GUARDAR";
            button9.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button10.Location = new Point(754, 10);
            button10.Name = "button10";
            button10.Size = new Size(98, 25);
            button10.TabIndex = 20;
            button10.Text = "ELIMINAR";
            button10.UseVisualStyleBackColor = true;
            // 
            // button11
            // 
            button11.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            button11.Location = new Point(962, 10);
            button11.Name = "button11";
            button11.Size = new Size(98, 27);
            button11.TabIndex = 21;
            button11.Text = "matriz";
            button11.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Location = new Point(399, 17);
            label8.Name = "label8";
            label8.Size = new Size(44, 20);
            label8.TabIndex = 24;
            label8.Text = "hasta";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Location = new Point(12, 15);
            label9.Name = "label9";
            label9.Size = new Size(55, 20);
            label9.TabIndex = 22;
            label9.Text = "Buscar:";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Location = new Point(258, 17);
            label10.Name = "label10";
            label10.Size = new Size(49, 20);
            label10.TabIndex = 23;
            label10.Text = "desde";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = SystemColors.Window;
            ClientSize = new Size(1080, 611);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Pagos";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            materialTabControl12.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            tabPage2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            panel8.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnBackup;
        private TextBox txtDesde;
        private TextBox txtHasta;
        private Button btn_multiples;
        private Label label1;
        private Button button1;
        private MaterialSkin.Controls.MaterialMultiLineTextBox txtErrores;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label5;
        private Label label4;
        private PictureBox pictureBox1;
        private MaterialSkin.Controls.MaterialTabControl materialTabControl12;
        private TabPage tabPage1;
        private Panel panel4;
        private MaterialSkin.Controls.MaterialMultiLineTextBox txt_busqueda;
        private DateTimePicker dateTimePicker2;
        private Button button2;
        private DateTimePicker dateTimePicker1;
        private Button button6;
        private Button button3;
        private Button BTN_DESCONCILIACIONES;
        private Label label3;
        private Label label7;
        private Label label2;
        private DataGridView dataGridView1;
        private Label label6;
        private TabPage tabPage2;
        private Button button4;
        private Panel panel5;
        private Panel panel7;
        private Panel panel9;
        private Panel panel8;
        private ListBox ltb_desconciliaciones;
        private Panel panel6;
        private MaterialSkin.Controls.MaterialMultiLineTextBox materialMultiLineTextBox2;
        private DateTimePicker dateTimePicker3;
        private Button button7;
        private DateTimePicker dateTimePicker4;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Label label8;
        private Label label9;
        private Label label10;
        private DataGridView dataGridView2;
        private Panel panel10;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button5;
    }
}
