namespace CafeDigital2025
{
    partial class frmCarta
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
            userControl11 = new UserControl1();
            userControl12 = new UserControl1();
            userControl13 = new UserControl1();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnCancelar = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Maroon;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(280, 9);
            label1.Name = "label1";
            label1.Size = new Size(231, 53);
            label1.TabIndex = 1;
            label1.Text = "Nuestra Carta";
            label1.Click += label1_Click;
            // 
            // userControl11
            // 
            userControl11.Location = new Point(291, 291);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(206, 92);
            userControl11.TabIndex = 2;
            // 
            // userControl12
            // 
            userControl12.Location = new Point(291, 187);
            userControl12.Name = "userControl12";
            userControl12.Size = new Size(206, 98);
            userControl12.TabIndex = 3;
            // 
            // userControl13
            // 
            userControl13.Location = new Point(291, 84);
            userControl13.Name = "userControl13";
            userControl13.Size = new Size(206, 97);
            userControl13.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(386, 129);
            label2.Name = "label2";
            label2.Size = new Size(99, 25);
            label2.TabIndex = 5;
            label2.Text = "Café Latte";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(397, 236);
            label3.Name = "label3";
            label3.Size = new Size(82, 25);
            label3.TabIndex = 6;
            label3.Text = "te verde";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Maroon;
            label4.Location = new Point(397, 334);
            label4.Name = "label4";
            label4.Size = new Size(88, 25);
            label4.TabIndex = 7;
            label4.Text = "cruissant";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Maroon;
            btnCancelar.ForeColor = SystemColors.ControlLightLight;
            btnCancelar.Location = new Point(353, 389);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 45);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cerrar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Maroon;
            label5.Location = new Point(90, 73);
            label5.Name = "label5";
            label5.Size = new Size(204, 25);
            label5.TabIndex = 9;
            label5.Text = "Productos disponibles:";
            // 
            // frmCarta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(btnCancelar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(userControl13);
            Controls.Add(userControl12);
            Controls.Add(userControl11);
            Controls.Add(label1);
            Name = "frmCarta";
            Text = "Carta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private UserControl1 userControl11;
        private UserControl1 userControl12;
        private UserControl1 userControl13;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnCancelar;
        private Label label5;
    }
}