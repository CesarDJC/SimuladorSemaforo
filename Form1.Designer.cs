namespace SimuladorSemaforo
{
    partial class Form1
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
            numRecursos = new NumericUpDown();
            btnIniciar = new Button();
            btnAgregarProceso = new Button();
            lstLog = new ListBox();
            ((System.ComponentModel.ISupportInitialize)numRecursos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(182, 72);
            label1.Name = "label1";
            label1.Size = new Size(161, 25);
            label1.TabIndex = 0;
            label1.Text = "Recursos iniciales";
            // 
            // numRecursos
            // 
            numRecursos.Location = new Point(392, 72);
            numRecursos.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numRecursos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRecursos.Name = "numRecursos";
            numRecursos.Size = new Size(150, 27);
            numRecursos.TabIndex = 1;
            numRecursos.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(182, 129);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(117, 56);
            btnIniciar.TabIndex = 2;
            btnIniciar.Text = "Iniciar Simulación";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnAgregarProceso
            // 
            btnAgregarProceso.Location = new Point(392, 129);
            btnAgregarProceso.Name = "btnAgregarProceso";
            btnAgregarProceso.Size = new Size(117, 56);
            btnAgregarProceso.TabIndex = 3;
            btnAgregarProceso.Text = "Añadir Proceso";
            btnAgregarProceso.UseVisualStyleBackColor = true;
            btnAgregarProceso.Click += btnAgregarProceso_Click;
            // 
            // lstLog
            // 
            lstLog.Dock = DockStyle.Bottom;
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(0, 206);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(800, 244);
            lstLog.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstLog);
            Controls.Add(btnAgregarProceso);
            Controls.Add(btnIniciar);
            Controls.Add(numRecursos);
            Controls.Add(label1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Semaforo";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numRecursos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numRecursos;
        private Button btnIniciar;
        private Button btnAgregarProceso;
        private ListBox lstLog;
    }
}
