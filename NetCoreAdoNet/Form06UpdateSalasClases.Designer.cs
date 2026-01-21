namespace NetCoreAdoNet
{
    partial class Form06UpdateSalasClases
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
            btnUpdateSalas = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            lstSalas = new ListBox();
            Salas = new Label();
            SuspendLayout();
            // 
            // btnUpdateSalas
            // 
            btnUpdateSalas.Location = new Point(253, 81);
            btnUpdateSalas.Name = "btnUpdateSalas";
            btnUpdateSalas.Size = new Size(139, 35);
            btnUpdateSalas.TabIndex = 9;
            btnUpdateSalas.Text = "Update salas";
            btnUpdateSalas.UseVisualStyleBackColor = true;
            btnUpdateSalas.Click += btnUpdateSalas_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(253, 24);
            label2.Name = "label2";
            label2.Size = new Size(87, 15);
            label2.TabIndex = 8;
            label2.Text = "Nuevo nombre";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(253, 42);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(139, 23);
            textBox1.TabIndex = 7;
            // 
            // lstSalas
            // 
            lstSalas.FormattingEnabled = true;
            lstSalas.Location = new Point(25, 42);
            lstSalas.Name = "lstSalas";
            lstSalas.Size = new Size(200, 184);
            lstSalas.TabIndex = 6;
            // 
            // Salas
            // 
            Salas.AutoSize = true;
            Salas.Location = new Point(25, 24);
            Salas.Name = "Salas";
            Salas.Size = new Size(33, 15);
            Salas.TabIndex = 5;
            Salas.Text = "Salas";
            // 
            // Form06UpdateSalasClases
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 253);
            Controls.Add(btnUpdateSalas);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(lstSalas);
            Controls.Add(Salas);
            Name = "Form06UpdateSalasClases";
            Text = "Form06UpdateSalasClases";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdateSalas;
        private Label label2;
        private TextBox textBox1;
        private ListBox lstSalas;
        private Label Salas;
    }
}