namespace Ogrenci
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.grid_Liste = new System.Windows.Forms.DataGridView();
            this.Grid2 = new System.Windows.Forms.DataGridView();
            this.btnOgrenciEkle = new System.Windows.Forms.Button();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Soyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Numara = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DogumTarihi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_KayitGuncelle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_Sil = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Liste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Grid2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(50, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Öğrenci Listesi";
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.Location = new System.Drawing.Point(251, 23);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(124, 41);
            this.btnGuncelle.TabIndex = 1;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = true;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // grid_Liste
            // 
            this.grid_Liste.AllowUserToAddRows = false;
            this.grid_Liste.AllowUserToDeleteRows = false;
            this.grid_Liste.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.grid_Liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_Liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Ad,
            this.Soyad,
            this.Numara,
            this.DogumTarihi,
            this.btn_KayitGuncelle,
            this.btn_Sil});
            this.grid_Liste.Location = new System.Drawing.Point(42, 77);
            this.grid_Liste.Name = "grid_Liste";
            this.grid_Liste.ReadOnly = true;
            this.grid_Liste.RowHeadersWidth = 62;
            this.grid_Liste.RowTemplate.Height = 28;
            this.grid_Liste.Size = new System.Drawing.Size(694, 150);
            this.grid_Liste.TabIndex = 1;
            this.grid_Liste.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_Liste_CellClick);
            this.grid_Liste.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_Liste_CellContentClick);
            // 
            // Grid2
            // 
            this.Grid2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Grid2.Location = new System.Drawing.Point(42, 245);
            this.Grid2.Name = "Grid2";
            this.Grid2.RowHeadersWidth = 62;
            this.Grid2.RowTemplate.Height = 28;
            this.Grid2.Size = new System.Drawing.Size(694, 150);
            this.Grid2.TabIndex = 3;
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.Location = new System.Drawing.Point(482, 23);
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.Size = new System.Drawing.Size(156, 48);
            this.btnOgrenciEkle.TabIndex = 4;
            this.btnOgrenciEkle.Text = "Öğrenci Ekle";
            this.btnOgrenciEkle.UseVisualStyleBackColor = true;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // ID
            // 
            this.ID.DataPropertyName = "Id";
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 8;
            this.ID.Name = "ID";
            this.ID.Width = 62;
            // 
            // Ad
            // 
            this.Ad.DataPropertyName = "Ad";
            this.Ad.HeaderText = "Ad";
            this.Ad.MinimumWidth = 8;
            this.Ad.Name = "Ad";
            this.Ad.Width = 65;
            // 
            // Soyad
            // 
            this.Soyad.DataPropertyName = "Soyad";
            this.Soyad.HeaderText = "Soyad";
            this.Soyad.MinimumWidth = 8;
            this.Soyad.Name = "Soyad";
            this.Soyad.Width = 90;
            // 
            // Numara
            // 
            this.Numara.DataPropertyName = "Numara";
            this.Numara.HeaderText = "Numara";
            this.Numara.MinimumWidth = 8;
            this.Numara.Name = "Numara";
            this.Numara.Width = 101;
            // 
            // DogumTarihi
            // 
            this.DogumTarihi.DataPropertyName = "DogumTarihi";
            this.DogumTarihi.HeaderText = "Doğum Tarihi";
            this.DogumTarihi.MinimumWidth = 8;
            this.DogumTarihi.Name = "DogumTarihi";
            this.DogumTarihi.Width = 139;
            // 
            // btn_KayitGuncelle
            // 
            this.btn_KayitGuncelle.HeaderText = "Güncelle";
            this.btn_KayitGuncelle.MinimumWidth = 8;
            this.btn_KayitGuncelle.Name = "btn_KayitGuncelle";
            this.btn_KayitGuncelle.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.btn_KayitGuncelle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.btn_KayitGuncelle.Width = 108;
            // 
            // btn_Sil
            // 
            this.btn_Sil.HeaderText = "Sil";
            this.btn_Sil.MinimumWidth = 8;
            this.btn_Sil.Name = "btn_Sil";
            this.btn_Sil.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.btn_Sil.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.btn_Sil.Width = 62;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(769, 415);
            this.Controls.Add(this.btnOgrenciEkle);
            this.Controls.Add(this.Grid2);
            this.Controls.Add(this.grid_Liste);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid_Liste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Grid2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.DataGridView grid_Liste;
        private System.Windows.Forms.DataGridView Grid2;
        private System.Windows.Forms.Button btnOgrenciEkle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Soyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Numara;
        private System.Windows.Forms.DataGridViewTextBoxColumn DogumTarihi;
        private System.Windows.Forms.DataGridViewButtonColumn btn_KayitGuncelle;
        private System.Windows.Forms.DataGridViewButtonColumn btn_Sil;
    }
}

