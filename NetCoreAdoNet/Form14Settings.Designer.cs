namespace NetCoreAdoNet
{
    partial class Form14Settings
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
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnLeerSettings = new Button();
            lblConexion = new Label();
            btnLeerHelperConfiguration = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(39, 127);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(146, 128);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(238, 127);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(146, 128);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // btnLeerSettings
            // 
            btnLeerSettings.Location = new Point(39, 37);
            btnLeerSettings.Name = "btnLeerSettings";
            btnLeerSettings.Size = new Size(99, 34);
            btnLeerSettings.TabIndex = 2;
            btnLeerSettings.Text = "Leer Settings";
            btnLeerSettings.UseVisualStyleBackColor = true;
            btnLeerSettings.Click += btnLeerSettings_Click;
            // 
            // lblConexion
            // 
            lblConexion.AutoSize = true;
            lblConexion.Location = new Point(39, 87);
            lblConexion.Name = "lblConexion";
            lblConexion.Size = new Size(71, 15);
            lblConexion.TabIndex = 3;
            lblConexion.Text = "lblConexion";
            // 
            // btnLeerHelperConfiguration
            // 
            btnLeerHelperConfiguration.Location = new Point(257, 37);
            btnLeerHelperConfiguration.Name = "btnLeerHelperConfiguration";
            btnLeerHelperConfiguration.Size = new Size(103, 41);
            btnLeerHelperConfiguration.TabIndex = 4;
            btnLeerHelperConfiguration.Text = "Leer Helper Configuration";
            btnLeerHelperConfiguration.UseVisualStyleBackColor = true;
            btnLeerHelperConfiguration.Click += btnLeerHelperConfiguration_Click;
            // 
            // Form14Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(425, 302);
            Controls.Add(btnLeerHelperConfiguration);
            Controls.Add(lblConexion);
            Controls.Add(btnLeerSettings);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form14Settings";
            Text = "Form14Settings";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnLeerSettings;
        private Label lblConexion;
        private Button btnLeerHelperConfiguration;
    }
}