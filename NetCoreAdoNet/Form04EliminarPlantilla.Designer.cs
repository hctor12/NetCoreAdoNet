namespace NetCoreAdoNet
{
    partial class Form04EliminarPlantilla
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
            btnEliminarEnfermo = new Button();
            lstPlantilla = new ListBox();
            label2 = new Label();
            txtPlantilla = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnEliminarEnfermo
            // 
            btnEliminarEnfermo.Location = new Point(16, 70);
            btnEliminarEnfermo.Name = "btnEliminarEnfermo";
            btnEliminarEnfermo.Size = new Size(100, 51);
            btnEliminarEnfermo.TabIndex = 9;
            btnEliminarEnfermo.Text = "Eliminar plantilla";
            btnEliminarEnfermo.UseVisualStyleBackColor = true;
            btnEliminarEnfermo.Click += btnEliminarEnfermo_Click;
            // 
            // lstPlantilla
            // 
            lstPlantilla.FormattingEnabled = true;
            lstPlantilla.Location = new Point(161, 41);
            lstPlantilla.Name = "lstPlantilla";
            lstPlantilla.Size = new Size(210, 154);
            lstPlantilla.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(161, 23);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 7;
            label2.Text = "Plantilla";
            // 
            // txtPlantilla
            // 
            txtPlantilla.Location = new Point(16, 41);
            txtPlantilla.Name = "txtPlantilla";
            txtPlantilla.Size = new Size(100, 23);
            txtPlantilla.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 23);
            label1.Name = "label1";
            label1.Size = new Size(74, 15);
            label1.TabIndex = 5;
            label1.Text = "NºEmpleado";
            // 
            // Form04EliminarPlantilla
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 225);
            Controls.Add(btnEliminarEnfermo);
            Controls.Add(lstPlantilla);
            Controls.Add(label2);
            Controls.Add(txtPlantilla);
            Controls.Add(label1);
            Name = "Form04EliminarPlantilla";
            Text = "Form04EliminarPlantilla";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEliminarEnfermo;
        private ListBox lstPlantilla;
        private Label label2;
        private TextBox txtPlantilla;
        private Label label1;
    }
}