namespace C21
{
    partial class CHART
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
            formsPlot = new ScottPlot.WinForms.FormsPlot();
            panel1 = new Panel();
            panel2 = new Panel();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // formsPlot
            // 
            formsPlot.DisplayScale = 1F;
            formsPlot.Location = new Point(3, 15);
            formsPlot.Name = "formsPlot";
            formsPlot.Size = new Size(387, 312);
            formsPlot.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(formsPlot);
            panel1.Location = new Point(130, 50);
            panel1.Name = "panel1";
            panel1.Size = new Size(393, 330);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.Controls.Add(formsPlot1);
            panel2.Location = new Point(610, 50);
            panel2.Name = "panel2";
            panel2.Size = new Size(382, 330);
            panel2.TabIndex = 4;
            // 
            // formsPlot1
            // 
            formsPlot1.DisplayScale = 1F;
            formsPlot1.Location = new Point(3, 12);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(376, 315);
            formsPlot1.TabIndex = 2;
            // 
            // CHART
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "CHART";
            Size = new Size(1219, 560);
            Load += CHART_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ScottPlot.WinForms.FormsPlot formsPlot;
        private Panel panel1;
        private Panel panel2;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
    }
}
