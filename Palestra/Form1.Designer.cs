namespace Palestra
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
            panel1 = new Panel();
            btnSequenza = new Button();
            btnTipo = new Button();
            btnLuogo = new Button();
            btnMassimo = new Button();
            btnSalva = new Button();
            comboTipo = new ComboBox();
            label3 = new Label();
            txtLuogo = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtDurata = new TextBox();
            listBox1 = new ListBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(btnSequenza);
            panel1.Controls.Add(btnTipo);
            panel1.Controls.Add(btnLuogo);
            panel1.Controls.Add(btnMassimo);
            panel1.Controls.Add(btnSalva);
            panel1.Controls.Add(comboTipo);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtLuogo);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtDurata);
            panel1.Controls.Add(listBox1);
            panel1.Location = new Point(-2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 455);
            panel1.TabIndex = 0;
            // 
            // btnSequenza
            // 
            btnSequenza.Location = new Point(199, 391);
            btnSequenza.Name = "btnSequenza";
            btnSequenza.Size = new Size(77, 47);
            btnSequenza.TabIndex = 13;
            btnSequenza.Text = "Sequenza";
            btnSequenza.UseVisualStyleBackColor = true;
            // 
            // btnTipo
            // 
            btnTipo.Location = new Point(448, 391);
            btnTipo.Name = "btnTipo";
            btnTipo.Size = new Size(77, 47);
            btnTipo.TabIndex = 12;
            btnTipo.Text = "Tipo";
            btnTipo.UseVisualStyleBackColor = true;
            // 
            // btnLuogo
            // 
            btnLuogo.Location = new Point(282, 391);
            btnLuogo.Name = "btnLuogo";
            btnLuogo.Size = new Size(77, 47);
            btnLuogo.TabIndex = 11;
            btnLuogo.Text = "Luogo";
            btnLuogo.UseVisualStyleBackColor = true;
            // 
            // btnMassimo
            // 
            btnMassimo.Location = new Point(365, 391);
            btnMassimo.Name = "btnMassimo";
            btnMassimo.Size = new Size(77, 47);
            btnMassimo.TabIndex = 10;
            btnMassimo.Text = "Massimo";
            btnMassimo.UseVisualStyleBackColor = true;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(531, 391);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(77, 47);
            btnSalva.TabIndex = 9;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // comboTipo
            // 
            comboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTipo.FormattingEnabled = true;
            comboTipo.Items.AddRange(new object[] { "Corsa", "Nuoto", "Pesi" });
            comboTipo.Location = new Point(238, 29);
            comboTipo.Name = "comboTipo";
            comboTipo.Size = new Size(121, 23);
            comboTipo.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(611, 29);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 6;
            label3.Text = "Luogo";
            // 
            // txtLuogo
            // 
            txtLuogo.Location = new Point(487, 29);
            txtLuogo.Name = "txtLuogo";
            txtLuogo.Size = new Size(118, 23);
            txtLuogo.TabIndex = 5;
            txtLuogo.KeyPress += txtLuogo_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(365, 29);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 4;
            label2.Text = "Tipo di attività";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(149, 29);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 2;
            label1.Text = "Durata";
            // 
            // txtDurata
            // 
            txtDurata.Location = new Point(25, 26);
            txtDurata.Name = "txtDurata";
            txtDurata.Size = new Size(118, 23);
            txtDurata.TabIndex = 1;
            txtDurata.KeyDown += txtDurata_KeyDown;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(14, 60);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(776, 319);
            listBox1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtDurata;
        private ListBox listBox1;
        private ComboBox comboTipo;
        private Label label3;
        private TextBox txtLuogo;
        private Label label2;
        private Label label1;
        private Button btnSalva;
        private Button btnSequenza;
        private Button btnTipo;
        private Button btnLuogo;
        private Button btnMassimo;
    }
}
