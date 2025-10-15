namespace CafeDigital2025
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
            button1 = new Button();
            button2 = new Button();
            menuStrip1 = new MenuStrip();
            cartaToolStripMenuItem = new ToolStripMenuItem();
            pedidosToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            label3 = new Label();
            userControl11 = new UserControl1();
            label4 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.Maroon;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(253, 47);
            label1.Name = "label1";
            label1.Size = new Size(283, 52);
            label1.TabIndex = 0;
            label1.Text = "Cafe Digital 2025";
            // 
            // button1
            // 
            button1.AutoSize = true;
            button1.BackColor = Color.DarkGreen;
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(159, 282);
            button1.Name = "button1";
            button1.Size = new Size(132, 58);
            button1.TabIndex = 1;
            button1.Text = "VER CARTA";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.AutoSize = true;
            button2.BackColor = Color.OrangeRed;
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(553, 282);
            button2.Name = "button2";
            button2.Size = new Size(137, 58);
            button2.TabIndex = 2;
            button2.Text = "HACER PEDIDO";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.SaddleBrown;
            menuStrip1.Items.AddRange(new ToolStripItem[] { cartaToolStripMenuItem, pedidosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // cartaToolStripMenuItem
            // 
            cartaToolStripMenuItem.ForeColor = SystemColors.ButtonFace;
            cartaToolStripMenuItem.Name = "cartaToolStripMenuItem";
            cartaToolStripMenuItem.Size = new Size(47, 20);
            cartaToolStripMenuItem.Text = "Carta";
            // 
            // pedidosToolStripMenuItem
            // 
            pedidosToolStripMenuItem.ForeColor = SystemColors.ButtonFace;
            pedidosToolStripMenuItem.Name = "pedidosToolStripMenuItem";
            pedidosToolStripMenuItem.Size = new Size(61, 20);
            pedidosToolStripMenuItem.Text = "Pedidos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Maroon;
            label2.Location = new Point(138, 145);
            label2.Name = "label2";
            label2.Size = new Size(540, 40);
            label2.TabIndex = 4;
            label2.Text = "Bienvenido a nuestro quiosco digital  !!!";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Maroon;
            label3.Location = new Point(60, 215);
            label3.Name = "label3";
            label3.Size = new Size(702, 45);
            label3.TabIndex = 5;
            label3.Text = "Selecciona una parte del menu para comenzar:";
            // 
            // userControl11
            // 
            userControl11.Location = new Point(297, 302);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(239, 136);
            userControl11.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.SeaShell;
            label4.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Brown;
            label4.Location = new Point(410, 367);
            label4.Name = "label4";
            label4.Size = new Size(113, 25);
            label4.TabIndex = 7;
            label4.Text = "Café del día";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(userControl11);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "CafeDigital2025";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cartaToolStripMenuItem;
        private ToolStripMenuItem pedidosToolStripMenuItem;
        private Label label2;
        private Label label3;
        private UserControl1 userControl11;
        private Label label4;
    }
}
