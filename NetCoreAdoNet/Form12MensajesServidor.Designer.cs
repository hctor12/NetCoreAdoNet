namespace NetCoreAdoNet
{
    partial class Form12MensajesServidor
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
            label1 = new Label();
            txtId = new TextBox();
            txtNombre = new TextBox();
            label2 = new Label();
            txtLocalidad = new TextBox();
            label3 = new Label();
            label4 = new Label();
            lblServidor = new Label();
            btnNuevoDepartamento = new Button();
            lstDepartamentos = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 21);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 0;
            label1.Text = "Id";
            // 
            // txtId
            // 
            txtId.Location = new Point(21, 39);
            txtId.Name = "txtId";
            txtId.Size = new Size(81, 23);
            txtId.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(21, 103);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(119, 23);
            txtNombre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 85);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 2;
            label2.Text = "Nombre";
            // 
            // txtLocalidad
            // 
            txtLocalidad.Location = new Point(21, 168);
            txtLocalidad.Name = "txtLocalidad";
            txtLocalidad.Size = new Size(119, 23);
            txtLocalidad.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 150);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 4;
            label3.Text = "Localidad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(189, 21);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 6;
            label4.Text = "Departamentos";
            // 
            // lblServidor
            // 
            lblServidor.AutoSize = true;
            lblServidor.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServidor.ForeColor = SystemColors.HotTrack;
            lblServidor.Location = new Point(21, 277);
            lblServidor.Name = "lblServidor";
            lblServidor.Size = new Size(68, 15);
            lblServidor.TabIndex = 7;
            lblServidor.Text = "lblServidor";
            // 
            // btnNuevoDepartamento
            // 
            btnNuevoDepartamento.Location = new Point(21, 207);
            btnNuevoDepartamento.Name = "btnNuevoDepartamento";
            btnNuevoDepartamento.Size = new Size(119, 46);
            btnNuevoDepartamento.TabIndex = 8;
            btnNuevoDepartamento.Text = "Nuevo departamento";
            btnNuevoDepartamento.UseVisualStyleBackColor = true;
            btnNuevoDepartamento.Click += btnNuevoDepartamento_Click;
            // 
            // lstDepartamentos
            // 
            lstDepartamentos.FormattingEnabled = true;
            lstDepartamentos.Location = new Point(189, 39);
            lstDepartamentos.Name = "lstDepartamentos";
            lstDepartamentos.Size = new Size(292, 214);
            lstDepartamentos.TabIndex = 9;
            // 
            // Form12MensajesServidor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 311);
            Controls.Add(lstDepartamentos);
            Controls.Add(btnNuevoDepartamento);
            Controls.Add(lblServidor);
            Controls.Add(label4);
            Controls.Add(txtLocalidad);
            Controls.Add(label3);
            Controls.Add(txtNombre);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(label1);
            Name = "Form12MensajesServidor";
            Text = "Form12MensajesServidor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtId;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtLocalidad;
        private Label label3;
        private Label label4;
        private Label lblServidor;
        private Button btnNuevoDepartamento;
        private ListBox lstDepartamentos;
    }
}