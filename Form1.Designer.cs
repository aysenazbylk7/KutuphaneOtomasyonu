namespace KutuphaneOtomasyonu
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
            dataGridView1 = new DataGridView();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label1 = new Label();
            txtKitapId = new TextBox();
            txtKitapAdi = new TextBox();
            btnKitapEkle = new Button();
            btnKitapGuncelle = new Button();
            btnKitapSil = new Button();
            txtUyeId = new TextBox();
            txtTelefon = new TextBox();
            btnUyeEkle = new Button();
            btnUyeGuncelle = new Button();
            btnUyeSil = new Button();
            txtOduncUyeId = new TextBox();
            txtOduncKitapId = new TextBox();
            txtIslemId = new TextBox();
            btnOduncVer = new Button();
            btnIadeAl = new Button();
            txtYazarAdi = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtUyeAdSoyad = new TextBox();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(35, 37);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(690, 150);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(414, 380);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(182, 19);
            radioButton1.TabIndex = 2;
            radioButton1.TabStop = true;
            radioButton1.Text = "Toplam Ödünç Sayısını Göster";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(414, 405);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(201, 19);
            radioButton2.TabIndex = 3;
            radioButton2.TabStop = true;
            radioButton2.Text = "Bugün Ödünç Alan Üyeleri Listele";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(664, 407);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 4;
            label1.Click += label1_Click;
            // 
            // txtKitapId
            // 
            txtKitapId.Location = new Point(185, 193);
            txtKitapId.Name = "txtKitapId";
            txtKitapId.Size = new Size(100, 23);
            txtKitapId.TabIndex = 5;
            txtKitapId.TextChanged += txtKitapId_TextChanged_1;
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.Location = new Point(185, 224);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.Size = new Size(100, 23);
            txtKitapAdi.TabIndex = 6;
            txtKitapAdi.TextChanged += txtKitapAdi_TextChanged;
            // 
            // btnKitapEkle
            // 
            btnKitapEkle.Location = new Point(35, 280);
            btnKitapEkle.Name = "btnKitapEkle";
            btnKitapEkle.Size = new Size(122, 23);
            btnKitapEkle.TabIndex = 7;
            btnKitapEkle.Text = "Kitap Ekle";
            btnKitapEkle.UseVisualStyleBackColor = true;
            btnKitapEkle.Click += btnKitapEkle_Click;
            // 
            // btnKitapGuncelle
            // 
            btnKitapGuncelle.Location = new Point(35, 319);
            btnKitapGuncelle.Name = "btnKitapGuncelle";
            btnKitapGuncelle.Size = new Size(122, 23);
            btnKitapGuncelle.TabIndex = 8;
            btnKitapGuncelle.Text = "Kitap Güncelle";
            btnKitapGuncelle.UseVisualStyleBackColor = true;
            btnKitapGuncelle.Click += btnKitapGuncelle_Click;
            // 
            // btnKitapSil
            // 
            btnKitapSil.Location = new Point(35, 360);
            btnKitapSil.Name = "btnKitapSil";
            btnKitapSil.Size = new Size(122, 23);
            btnKitapSil.TabIndex = 9;
            btnKitapSil.Text = "Kitap Sil";
            btnKitapSil.UseVisualStyleBackColor = true;
            btnKitapSil.Click += btnKitapSil_Click;
            // 
            // txtUyeId
            // 
            txtUyeId.Location = new Point(438, 193);
            txtUyeId.Name = "txtUyeId";
            txtUyeId.Size = new Size(100, 23);
            txtUyeId.TabIndex = 10;
            txtUyeId.TextChanged += txtUyeId_TextChanged;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(438, 248);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(100, 23);
            txtTelefon.TabIndex = 12;
            txtTelefon.TextChanged += txtTelefon_TextChanged;
            // 
            // btnUyeEkle
            // 
            btnUyeEkle.Location = new Point(291, 285);
            btnUyeEkle.Name = "btnUyeEkle";
            btnUyeEkle.Size = new Size(120, 23);
            btnUyeEkle.TabIndex = 13;
            btnUyeEkle.Text = "Üye Ekle";
            btnUyeEkle.UseVisualStyleBackColor = true;
            btnUyeEkle.Click += btnUyeEkle_Click;
            // 
            // btnUyeGuncelle
            // 
            btnUyeGuncelle.Location = new Point(291, 314);
            btnUyeGuncelle.Name = "btnUyeGuncelle";
            btnUyeGuncelle.Size = new Size(120, 23);
            btnUyeGuncelle.TabIndex = 14;
            btnUyeGuncelle.Text = "Üye Güncelle";
            btnUyeGuncelle.UseVisualStyleBackColor = true;
            btnUyeGuncelle.Click += btnUyeGuncelle_Click;
            // 
            // btnUyeSil
            // 
            btnUyeSil.Location = new Point(291, 343);
            btnUyeSil.Name = "btnUyeSil";
            btnUyeSil.Size = new Size(120, 23);
            btnUyeSil.TabIndex = 15;
            btnUyeSil.Text = "Üye Sil";
            btnUyeSil.UseVisualStyleBackColor = true;
            btnUyeSil.Click += btnUyeSil_Click;
            // 
            // txtOduncUyeId
            // 
            txtOduncUyeId.Location = new Point(688, 195);
            txtOduncUyeId.Name = "txtOduncUyeId";
            txtOduncUyeId.Size = new Size(100, 23);
            txtOduncUyeId.TabIndex = 16;
            txtOduncUyeId.TextChanged += txtOduncUyeId_TextChanged;
            // 
            // txtOduncKitapId
            // 
            txtOduncKitapId.Location = new Point(688, 224);
            txtOduncKitapId.Name = "txtOduncKitapId";
            txtOduncKitapId.Size = new Size(100, 23);
            txtOduncKitapId.TabIndex = 17;
            txtOduncKitapId.TextChanged += txtOduncKitapId_TextChanged;
            // 
            // txtIslemId
            // 
            txtIslemId.Location = new Point(688, 254);
            txtIslemId.Name = "txtIslemId";
            txtIslemId.Size = new Size(100, 23);
            txtIslemId.TabIndex = 18;
            txtIslemId.TextChanged += txtIslemId_TextChanged;
            // 
            // btnOduncVer
            // 
            btnOduncVer.Location = new Point(593, 285);
            btnOduncVer.Name = "btnOduncVer";
            btnOduncVer.Size = new Size(132, 23);
            btnOduncVer.TabIndex = 19;
            btnOduncVer.Text = "Kitap Ödünç Ver";
            btnOduncVer.UseVisualStyleBackColor = true;
            btnOduncVer.Click += btnOduncVer_Click;
            // 
            // btnIadeAl
            // 
            btnIadeAl.Location = new Point(593, 319);
            btnIadeAl.Name = "btnIadeAl";
            btnIadeAl.Size = new Size(132, 23);
            btnIadeAl.TabIndex = 20;
            btnIadeAl.Text = "Kitabı İade Al";
            btnIadeAl.UseVisualStyleBackColor = true;
            btnIadeAl.Click += btnIadeAl_Click;
            // 
            // txtYazarAdi
            // 
            txtYazarAdi.Location = new Point(185, 253);
            txtYazarAdi.Name = "txtYazarAdi";
            txtYazarAdi.Size = new Size(100, 23);
            txtYazarAdi.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 198);
            label2.Name = "label2";
            label2.Size = new Size(147, 15);
            label2.TabIndex = 22;
            label2.Text = "Kitap ID (Sil/Güncelle için):";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 225);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 23;
            label3.Text = "Kitap Adı:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 251);
            label4.Name = "label4";
            label4.Size = new Size(58, 15);
            label4.TabIndex = 24;
            label4.Text = "Yazar Adı:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(292, 196);
            label5.Name = "label5";
            label5.Size = new Size(140, 15);
            label5.TabIndex = 25;
            label5.Text = "Üye ID (Sil/Güncelle için):";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(310, 224);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 26;
            label6.Text = "Ad Soyad:";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(310, 249);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 27;
            label7.Text = "Telefon:";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(544, 203);
            label8.Name = "label8";
            label8.Size = new Size(136, 15);
            label8.TabIndex = 28;
            label8.Text = "Üye ID (Kime Verilecek?):";
            label8.Click += label8_Click;
            // 
            // txtUyeAdSoyad
            // 
            txtUyeAdSoyad.Location = new Point(438, 222);
            txtUyeAdSoyad.Name = "txtUyeAdSoyad";
            txtUyeAdSoyad.Size = new Size(100, 23);
            txtUyeAdSoyad.TabIndex = 11;
            txtUyeAdSoyad.TextChanged += txtUyeAdSoyad_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(553, 230);
            label9.Name = "label9";
            label9.Size = new Size(129, 15);
            label9.TabIndex = 29;
            label9.Text = "Kitap ID (Hangi Kitap?):";
            label9.Click += label9_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(544, 259);
            label10.Name = "label10";
            label10.Size = new Size(138, 15);
            label10.TabIndex = 30;
            label10.Text = "İşlem No (İade Alınacak):";
            label10.Click += label10_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtYazarAdi);
            Controls.Add(btnIadeAl);
            Controls.Add(btnOduncVer);
            Controls.Add(txtIslemId);
            Controls.Add(txtOduncKitapId);
            Controls.Add(txtOduncUyeId);
            Controls.Add(btnUyeSil);
            Controls.Add(btnUyeGuncelle);
            Controls.Add(btnUyeEkle);
            Controls.Add(txtTelefon);
            Controls.Add(txtUyeAdSoyad);
            Controls.Add(txtUyeId);
            Controls.Add(btnKitapSil);
            Controls.Add(btnKitapGuncelle);
            Controls.Add(btnKitapEkle);
            Controls.Add(txtKitapAdi);
            Controls.Add(txtKitapId);
            Controls.Add(label1);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Kütüphane Otomasyon Sistemi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label1;
        private TextBox txtKitapId;
        private TextBox txtKitapAdi;
        private Button btnKitapEkle;
        private Button btnKitapGuncelle;
        private Button btnKitapSil;
        private TextBox txtUyeId;
        private TextBox txtTelefon;
        private Button btnUyeEkle;
        private Button btnUyeGuncelle;
        private Button btnUyeSil;
        private TextBox txtOduncUyeId;
        private TextBox txtOduncKitapId;
        private TextBox txtIslemId;
        private Button btnOduncVer;
        private Button btnIadeAl;
        private TextBox txtYazarAdi;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtUyeAdSoyad;
        private Label label9;
        private Label label10;
    }
}
