namespace nyproje
{
    partial class Form1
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
            this.txtOgrenciNo = new System.Windows.Forms.TextBox();
            this.cmbOgun = new System.Windows.Forms.ComboBox();
            this.numYukleme = new System.Windows.Forms.NumericUpDown();
            this.btnBakiyeYukle = new System.Windows.Forms.Button();
            this.btnGecisYap = new System.Windows.Forms.Button();
            this.lblBakiye = new System.Windows.Forms.Label();
            this.dgvGecisler = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numYukleme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecisler)).BeginInit();
            this.SuspendLayout();
            // 
            // txtOgrenciNo
            // 
            this.txtOgrenciNo.Location = new System.Drawing.Point(198, 35);
            this.txtOgrenciNo.Name = "txtOgrenciNo";
            this.txtOgrenciNo.Size = new System.Drawing.Size(100, 22);
            this.txtOgrenciNo.TabIndex = 0;
            this.txtOgrenciNo.Text = "Öğrenci No";
            // 
            // cmbOgun
            // 
            this.cmbOgun.FormattingEnabled = true;
            this.cmbOgun.Location = new System.Drawing.Point(403, 35);
            this.cmbOgun.Name = "cmbOgun";
            this.cmbOgun.Size = new System.Drawing.Size(121, 24);
            this.cmbOgun.TabIndex = 1;
            this.cmbOgun.Text = "Öğün";
            // 
            // numYukleme
            // 
            this.numYukleme.AccessibleName = "";
            this.numYukleme.DecimalPlaces = 2;
            this.numYukleme.Location = new System.Drawing.Point(758, 39);
            this.numYukleme.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numYukleme.Name = "numYukleme";
            this.numYukleme.Size = new System.Drawing.Size(120, 22);
            this.numYukleme.TabIndex = 2;
            this.numYukleme.Tag = "";
            // 
            // btnBakiyeYukle
            // 
            this.btnBakiyeYukle.Location = new System.Drawing.Point(956, 29);
            this.btnBakiyeYukle.Name = "btnBakiyeYukle";
            this.btnBakiyeYukle.Size = new System.Drawing.Size(115, 41);
            this.btnBakiyeYukle.TabIndex = 3;
            this.btnBakiyeYukle.Text = "Bakiye Yükle";
            this.btnBakiyeYukle.UseVisualStyleBackColor = true;
            this.btnBakiyeYukle.Click += new System.EventHandler(this.btnBakiyeYukle_Click);
            // 
            // btnGecisYap
            // 
            this.btnGecisYap.Location = new System.Drawing.Point(1095, 29);
            this.btnGecisYap.Name = "btnGecisYap";
            this.btnGecisYap.Size = new System.Drawing.Size(107, 41);
            this.btnGecisYap.TabIndex = 4;
            this.btnGecisYap.Text = "Geçiş Yap";
            this.btnGecisYap.UseVisualStyleBackColor = true;
            this.btnGecisYap.Click += new System.EventHandler(this.btnGecisYap_Click);
            // 
            // lblBakiye
            // 
            this.lblBakiye.AutoSize = true;
            this.lblBakiye.Location = new System.Drawing.Point(1239, 43);
            this.lblBakiye.Name = "lblBakiye";
            this.lblBakiye.Size = new System.Drawing.Size(55, 16);
            this.lblBakiye.TabIndex = 5;
            this.lblBakiye.Text = "Bakiye: ";
            // 
            // dgvGecisler
            // 
            this.dgvGecisler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGecisler.Location = new System.Drawing.Point(92, 105);
            this.dgvGecisler.Name = "dgvGecisler";
            this.dgvGecisler.RowHeadersWidth = 51;
            this.dgvGecisler.RowTemplate.Height = 24;
            this.dgvGecisler.Size = new System.Drawing.Size(1596, 650);
            this.dgvGecisler.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(687, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Tutar (TL)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1753, 788);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvGecisler);
            this.Controls.Add(this.lblBakiye);
            this.Controls.Add(this.btnGecisYap);
            this.Controls.Add(this.btnBakiyeYukle);
            this.Controls.Add(this.numYukleme);
            this.Controls.Add(this.cmbOgun);
            this.Controls.Add(this.txtOgrenciNo);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yemekhane Katılım ve Bakiye Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)(this.numYukleme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGecisler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtOgrenciNo;
        private System.Windows.Forms.ComboBox cmbOgun;
        private System.Windows.Forms.NumericUpDown numYukleme;
        private System.Windows.Forms.Button btnBakiyeYukle;
        private System.Windows.Forms.Button btnGecisYap;
        private System.Windows.Forms.Label lblBakiye;
        private System.Windows.Forms.DataGridView dgvGecisler;
        private System.Windows.Forms.Label label1;
    }
}