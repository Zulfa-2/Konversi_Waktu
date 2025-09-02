namespace Konversi_Waktu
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
            groupBox1 = new GroupBox();
            btnkonversi = new Button();
            label3 = new Label();
            txtinput = new TextBox();
            txthasil = new TextBox();
            cmbwaktu2 = new ComboBox();
            cmbwaktu1 = new ComboBox();
            label2 = new Label();
            label4 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Baskerville Old Face", 16F);
            label1.Location = new Point(313, 34);
            label1.Name = "label1";
            label1.Size = new Size(156, 25);
            label1.TabIndex = 0;
            label1.Text = "Konversi Waktu";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnkonversi);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtinput);
            groupBox1.Controls.Add(txthasil);
            groupBox1.Controls.Add(cmbwaktu2);
            groupBox1.Controls.Add(cmbwaktu1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(82, 159);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(660, 160);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Konversi Waktu";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnkonversi
            // 
            btnkonversi.BackColor = Color.WhiteSmoke;
            btnkonversi.Location = new Point(327, 110);
            btnkonversi.Name = "btnkonversi";
            btnkonversi.Size = new Size(75, 23);
            btnkonversi.TabIndex = 6;
            btnkonversi.Text = "Konversi";
            btnkonversi.UseVisualStyleBackColor = false;
            btnkonversi.Click += btnkonversi_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(352, 53);
            label3.Name = "label3";
            label3.Size = new Size(21, 21);
            label3.TabIndex = 5;
            label3.Text = "=";
            // 
            // txtinput
            // 
            txtinput.Location = new Point(125, 53);
            txtinput.Name = "txtinput";
            txtinput.Size = new Size(100, 23);
            txtinput.TabIndex = 4;
            txtinput.TextChanged += txtinput_TextChanged;
            // 
            // txthasil
            // 
            txthasil.BackColor = SystemColors.InactiveCaption;
            txthasil.Location = new Point(379, 53);
            txthasil.Name = "txthasil";
            txthasil.Size = new Size(100, 23);
            txthasil.TabIndex = 3;
            txthasil.TextChanged += txthasil_TextChanged;
            // 
            // cmbwaktu2
            // 
            cmbwaktu2.FormattingEnabled = true;
            cmbwaktu2.Items.AddRange(new object[] { "Tahun", "Bulan", "Minggu", "Hari", "Jam", "Menit", "Detik" });
            cmbwaktu2.Location = new Point(485, 53);
            cmbwaktu2.Name = "cmbwaktu2";
            cmbwaktu2.Size = new Size(121, 23);
            cmbwaktu2.TabIndex = 2;
            cmbwaktu2.SelectedIndexChanged += cmbwaktu2_SelectedIndexChanged;
            // 
            // cmbwaktu1
            // 
            cmbwaktu1.FormattingEnabled = true;
            cmbwaktu1.Items.AddRange(new object[] { "Tahun", "Bulan", "Minggu", "Hari", "Jam", "Menit", "Detik" });
            cmbwaktu1.Location = new Point(231, 53);
            cmbwaktu1.Name = "cmbwaktu1";
            cmbwaktu1.Size = new Size(121, 23);
            cmbwaktu1.TabIndex = 1;
            cmbwaktu1.SelectedIndexChanged += cmbwaktu1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 56);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 0;
            label2.Text = "Masukan Angka";
            label2.Click += label2_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(82, 118);
            label4.Name = "label4";
            label4.Size = new Size(619, 21);
            label4.TabIndex = 2;
            label4.Text = "Ketik jumlah yang ingin Anda konversi dalam kotak teks, untuk melihat hasilnya di tabel.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SkyBlue;
            ClientSize = new Size(819, 423);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private TextBox txtinput;
        private TextBox txthasil;
        private ComboBox cmbwaktu2;
        private ComboBox cmbwaktu1;
        private Label label2;
        private Button btnkonversi;
        private Label label3;
        private Label label4;
    }
}
