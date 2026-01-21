namespace NetCoreAdoNet
{
    partial class Form05UpdateSalas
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
            Salas = new Label();
            lstSalas = new ListBox();
            textBox1 = new TextBox();
            label2 = new Label();
            btnUpdateSalas = new Button();
            SuspendLayout();
            // 
            // Salas
            // 
            Salas.AutoSize = true;
            Salas.Location = new Point(23, 23);
            Salas.Name = "Salas";
            Salas.Size = new Size(33, 15);
            Salas.TabIndex = 0;
            Salas.Text = "Salas";
            // 
            // lstSalas
            // 
            lstSalas.FormattingEnabled = true;
            lstSalas.Location = new Point(23, 41);
            lstSalas.Name = "lstSalas";
            lstSalas.Size = new Size(200, 184);
            lstSalas.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(251, 41);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(139, 23);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 23);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 3;
            label2.Text = "Nuevo nombre";
            // 
            // btnUpdateSalas
            // 
            btnUpdateSalas.Location = new Point(251, 80);
            btnUpdateSalas.Name = "btnUpdateSalas";
            btnUpdateSalas.Size = new Size(139, 35);
            btnUpdateSalas.TabIndex = 4;
            btnUpdateSalas.Text = "Update salas";
            btnUpdateSalas.UseVisualStyleBackColor = true;
            btnUpdateSalas.Click += btnUpdateSalas_Click;
            // 
            // Form05UpdateSalas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 249);
            Controls.Add(btnUpdateSalas);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(lstSalas);
            Controls.Add(Salas);
            Name = "Form05UpdateSalas";
            Text = "Form05UpdateSalas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Salas;
        private ListBox lstSalas;
        private TextBox textBox1;
        private Label label2;
        private Button btnUpdateSalas;
    }
}