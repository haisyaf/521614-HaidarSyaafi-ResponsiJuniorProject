namespace responsi_dua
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
            this.tb_namadev = new System.Windows.Forms.TextBox();
            this.tb_bug = new System.Windows.Forms.TextBox();
            this.cb_proyek = new System.Windows.Forms.ComboBox();
            this.cb_status = new System.Windows.Forms.ComboBox();
            this.tb_fitur = new System.Windows.Forms.TextBox();
            this.lbl_namadev = new System.Windows.Forms.Label();
            this.lbl_proyek = new System.Windows.Forms.Label();
            this.lbl_status = new System.Windows.Forms.Label();
            this.lbl_fitur = new System.Windows.Forms.Label();
            this.lbl_bug = new System.Windows.Forms.Label();
            this.gb_dev = new System.Windows.Forms.GroupBox();
            this.gb_kinerja = new System.Windows.Forms.GroupBox();
            this.bt_insert = new System.Windows.Forms.Button();
            this.bt_delete = new System.Windows.Forms.Button();
            this.bt_update = new System.Windows.Forms.Button();
            this.dgv_tim = new System.Windows.Forms.DataGridView();
            this.bt_load = new System.Windows.Forms.Button();
            this.gb_dev.SuspendLayout();
            this.gb_kinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tim)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_namadev
            // 
            this.tb_namadev.Location = new System.Drawing.Point(100, 19);
            this.tb_namadev.Name = "tb_namadev";
            this.tb_namadev.Size = new System.Drawing.Size(121, 20);
            this.tb_namadev.TabIndex = 0;
            // 
            // tb_bug
            // 
            this.tb_bug.Location = new System.Drawing.Point(100, 45);
            this.tb_bug.Name = "tb_bug";
            this.tb_bug.Size = new System.Drawing.Size(76, 20);
            this.tb_bug.TabIndex = 1;
            // 
            // cb_proyek
            // 
            this.cb_proyek.FormattingEnabled = true;
            this.cb_proyek.Location = new System.Drawing.Point(100, 46);
            this.cb_proyek.Name = "cb_proyek";
            this.cb_proyek.Size = new System.Drawing.Size(121, 21);
            this.cb_proyek.TabIndex = 2;
            // 
            // cb_status
            // 
            this.cb_status.FormattingEnabled = true;
            this.cb_status.Location = new System.Drawing.Point(100, 73);
            this.cb_status.Name = "cb_status";
            this.cb_status.Size = new System.Drawing.Size(121, 21);
            this.cb_status.TabIndex = 3;
            // 
            // tb_fitur
            // 
            this.tb_fitur.Location = new System.Drawing.Point(100, 19);
            this.tb_fitur.Name = "tb_fitur";
            this.tb_fitur.Size = new System.Drawing.Size(76, 20);
            this.tb_fitur.TabIndex = 4;
            // 
            // lbl_namadev
            // 
            this.lbl_namadev.AutoSize = true;
            this.lbl_namadev.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_namadev.Location = new System.Drawing.Point(8, 25);
            this.lbl_namadev.Name = "lbl_namadev";
            this.lbl_namadev.Size = new System.Drawing.Size(38, 13);
            this.lbl_namadev.TabIndex = 5;
            this.lbl_namadev.Text = "Nama:";
            // 
            // lbl_proyek
            // 
            this.lbl_proyek.AutoSize = true;
            this.lbl_proyek.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_proyek.Location = new System.Drawing.Point(8, 54);
            this.lbl_proyek.Name = "lbl_proyek";
            this.lbl_proyek.Size = new System.Drawing.Size(43, 13);
            this.lbl_proyek.TabIndex = 6;
            this.lbl_proyek.Text = "Proyek:";
            // 
            // lbl_status
            // 
            this.lbl_status.AutoSize = true;
            this.lbl_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_status.Location = new System.Drawing.Point(8, 81);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(40, 13);
            this.lbl_status.TabIndex = 7;
            this.lbl_status.Text = "Status:";
            // 
            // lbl_fitur
            // 
            this.lbl_fitur.AutoSize = true;
            this.lbl_fitur.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fitur.Location = new System.Drawing.Point(8, 26);
            this.lbl_fitur.Name = "lbl_fitur";
            this.lbl_fitur.Size = new System.Drawing.Size(30, 13);
            this.lbl_fitur.TabIndex = 8;
            this.lbl_fitur.Text = "Fitur:";
            // 
            // lbl_bug
            // 
            this.lbl_bug.AutoSize = true;
            this.lbl_bug.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_bug.Location = new System.Drawing.Point(8, 52);
            this.lbl_bug.Name = "lbl_bug";
            this.lbl_bug.Size = new System.Drawing.Size(29, 13);
            this.lbl_bug.TabIndex = 9;
            this.lbl_bug.Text = "Bug:";
            // 
            // gb_dev
            // 
            this.gb_dev.Controls.Add(this.tb_namadev);
            this.gb_dev.Controls.Add(this.cb_proyek);
            this.gb_dev.Controls.Add(this.cb_status);
            this.gb_dev.Controls.Add(this.lbl_status);
            this.gb_dev.Controls.Add(this.lbl_namadev);
            this.gb_dev.Controls.Add(this.lbl_proyek);
            this.gb_dev.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_dev.Location = new System.Drawing.Point(56, 70);
            this.gb_dev.Name = "gb_dev";
            this.gb_dev.Size = new System.Drawing.Size(342, 109);
            this.gb_dev.TabIndex = 10;
            this.gb_dev.TabStop = false;
            this.gb_dev.Text = "DATA DEVELOPER";
            // 
            // gb_kinerja
            // 
            this.gb_kinerja.Controls.Add(this.tb_fitur);
            this.gb_kinerja.Controls.Add(this.tb_bug);
            this.gb_kinerja.Controls.Add(this.lbl_bug);
            this.gb_kinerja.Controls.Add(this.lbl_fitur);
            this.gb_kinerja.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_kinerja.Location = new System.Drawing.Point(420, 70);
            this.gb_kinerja.Name = "gb_kinerja";
            this.gb_kinerja.Size = new System.Drawing.Size(342, 109);
            this.gb_kinerja.TabIndex = 11;
            this.gb_kinerja.TabStop = false;
            this.gb_kinerja.Text = "DATA KINERJA";
            // 
            // bt_insert
            // 
            this.bt_insert.Location = new System.Drawing.Point(56, 197);
            this.bt_insert.Name = "bt_insert";
            this.bt_insert.Size = new System.Drawing.Size(75, 23);
            this.bt_insert.TabIndex = 12;
            this.bt_insert.Text = "Insert";
            this.bt_insert.UseVisualStyleBackColor = true;
            this.bt_insert.Click += new System.EventHandler(this.bt_insert_Click);
            // 
            // bt_delete
            // 
            this.bt_delete.Location = new System.Drawing.Point(687, 197);
            this.bt_delete.Name = "bt_delete";
            this.bt_delete.Size = new System.Drawing.Size(75, 23);
            this.bt_delete.TabIndex = 13;
            this.bt_delete.Text = "Delete";
            this.bt_delete.UseVisualStyleBackColor = true;
            this.bt_delete.Click += new System.EventHandler(this.bt_delete_Click);
            // 
            // bt_update
            // 
            this.bt_update.Location = new System.Drawing.Point(606, 197);
            this.bt_update.Name = "bt_update";
            this.bt_update.Size = new System.Drawing.Size(75, 23);
            this.bt_update.TabIndex = 14;
            this.bt_update.Text = "Update";
            this.bt_update.UseVisualStyleBackColor = true;
            this.bt_update.Click += new System.EventHandler(this.bt_update_Click);
            // 
            // dgv_tim
            // 
            this.dgv_tim.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tim.Location = new System.Drawing.Point(56, 251);
            this.dgv_tim.Name = "dgv_tim";
            this.dgv_tim.Size = new System.Drawing.Size(706, 150);
            this.dgv_tim.TabIndex = 15;
            this.dgv_tim.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_tim_CellClick);
            // 
            // bt_load
            // 
            this.bt_load.Location = new System.Drawing.Point(687, 407);
            this.bt_load.Name = "bt_load";
            this.bt_load.Size = new System.Drawing.Size(75, 23);
            this.bt_load.TabIndex = 16;
            this.bt_load.Text = "Load";
            this.bt_load.UseVisualStyleBackColor = true;
            this.bt_load.Click += new System.EventHandler(this.bt_load_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bt_load);
            this.Controls.Add(this.dgv_tim);
            this.Controls.Add(this.bt_update);
            this.Controls.Add(this.bt_delete);
            this.Controls.Add(this.bt_insert);
            this.Controls.Add(this.gb_kinerja);
            this.Controls.Add(this.gb_dev);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gb_dev.ResumeLayout(false);
            this.gb_dev.PerformLayout();
            this.gb_kinerja.ResumeLayout(false);
            this.gb_kinerja.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_tim)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_namadev;
        private System.Windows.Forms.TextBox tb_bug;
        private System.Windows.Forms.ComboBox cb_proyek;
        private System.Windows.Forms.ComboBox cb_status;
        private System.Windows.Forms.TextBox tb_fitur;
        private System.Windows.Forms.Label lbl_namadev;
        private System.Windows.Forms.Label lbl_proyek;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.Label lbl_fitur;
        private System.Windows.Forms.Label lbl_bug;
        private System.Windows.Forms.GroupBox gb_dev;
        private System.Windows.Forms.GroupBox gb_kinerja;
        private System.Windows.Forms.Button bt_insert;
        private System.Windows.Forms.Button bt_delete;
        private System.Windows.Forms.Button bt_update;
        private System.Windows.Forms.DataGridView dgv_tim;
        private System.Windows.Forms.Button bt_load;
    }
}

