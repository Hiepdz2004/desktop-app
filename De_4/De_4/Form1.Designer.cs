namespace De_4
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
            tbma = new TextBox();
            tbsoluong = new TextBox();
            tbgia = new TextBox();
            tbmota = new TextBox();
            tbten = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            btthem = new Button();
            btsua = new Button();
            tbtimkiem = new TextBox();
            btload = new Button();
            btxoa = new Button();
            bttimkiem = new Button();
            btxoall = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 91);
            label1.Name = "label1";
            label1.Size = new Size(115, 19);
            label1.TabIndex = 0;
            label1.Text = "Mã Sản Phẩm";
            // 
            // tbma
            // 
            tbma.Enabled = false;
            tbma.Location = new Point(159, 88);
            tbma.Margin = new Padding(3, 4, 3, 4);
            tbma.Name = "tbma";
            tbma.Size = new Size(114, 27);
            tbma.TabIndex = 5;
            // 
            // tbsoluong
            // 
            tbsoluong.Location = new Point(159, 277);
            tbsoluong.Margin = new Padding(3, 4, 3, 4);
            tbsoluong.Name = "tbsoluong";
            tbsoluong.Size = new Size(114, 27);
            tbsoluong.TabIndex = 6;
            // 
            // tbgia
            // 
            tbgia.Location = new Point(159, 212);
            tbgia.Margin = new Padding(3, 4, 3, 4);
            tbgia.Name = "tbgia";
            tbgia.Size = new Size(114, 27);
            tbgia.TabIndex = 7;
            // 
            // tbmota
            // 
            tbmota.Location = new Point(159, 345);
            tbmota.Margin = new Padding(3, 4, 3, 4);
            tbmota.Name = "tbmota";
            tbmota.Size = new Size(114, 27);
            tbmota.TabIndex = 8;
            // 
            // tbten
            // 
            tbten.Location = new Point(159, 151);
            tbten.Margin = new Padding(3, 4, 3, 4);
            tbten.Name = "tbten";
            tbten.Size = new Size(114, 27);
            tbten.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(26, 153);
            label6.Name = "label6";
            label6.Size = new Size(122, 19);
            label6.TabIndex = 10;
            label6.Text = "Tên Sản Phẩm";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(26, 215);
            label5.Name = "label5";
            label5.Size = new Size(35, 19);
            label5.TabIndex = 11;
            label5.Text = "Giá";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 348);
            label2.Name = "label2";
            label2.Size = new Size(56, 19);
            label2.TabIndex = 12;
            label2.Text = "Mô Tả";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(26, 280);
            label3.Name = "label3";
            label3.Size = new Size(89, 19);
            label3.TabIndex = 13;
            label3.Text = "Số Lượng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 192);
            label4.Location = new Point(291, 9);
            label4.Name = "label4";
            label4.Size = new Size(326, 43);
            label4.TabIndex = 14;
            label4.Text = "Quản Lý Sản Phẩm";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(291, 88);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(447, 295);
            dataGridView1.TabIndex = 15;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btthem
            // 
            btthem.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btthem.Location = new Point(302, 391);
            btthem.Margin = new Padding(3, 4, 3, 4);
            btthem.Name = "btthem";
            btthem.Size = new Size(86, 31);
            btthem.TabIndex = 16;
            btthem.Text = "Thêm";
            btthem.UseVisualStyleBackColor = true;
            btthem.Click += btthem_Click;
            // 
            // btsua
            // 
            btsua.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btsua.Location = new Point(416, 391);
            btsua.Margin = new Padding(3, 4, 3, 4);
            btsua.Name = "btsua";
            btsua.Size = new Size(86, 31);
            btsua.TabIndex = 17;
            btsua.Text = "Sửa";
            btsua.UseVisualStyleBackColor = true;
            btsua.Click += btsua_Click;
            // 
            // tbtimkiem
            // 
            tbtimkiem.Location = new Point(759, 91);
            tbtimkiem.Margin = new Padding(3, 4, 3, 4);
            tbtimkiem.Name = "tbtimkiem";
            tbtimkiem.Size = new Size(114, 27);
            tbtimkiem.TabIndex = 21;
            // 
            // btload
            // 
            btload.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btload.Location = new Point(642, 391);
            btload.Margin = new Padding(3, 4, 3, 4);
            btload.Name = "btload";
            btload.Size = new Size(86, 31);
            btload.TabIndex = 22;
            btload.Text = "Load";
            btload.UseVisualStyleBackColor = true;
            btload.Click += btload_Click;
            // 
            // btxoa
            // 
            btxoa.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btxoa.Location = new Point(530, 391);
            btxoa.Margin = new Padding(3, 4, 3, 4);
            btxoa.Name = "btxoa";
            btxoa.Size = new Size(86, 31);
            btxoa.TabIndex = 23;
            btxoa.Text = "Xóa";
            btxoa.UseVisualStyleBackColor = true;
            btxoa.Click += btxoa_Click;
            // 
            // bttimkiem
            // 
            bttimkiem.BackColor = SystemColors.MenuHighlight;
            bttimkiem.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bttimkiem.Location = new Point(788, 130);
            bttimkiem.Margin = new Padding(3, 4, 3, 4);
            bttimkiem.Name = "bttimkiem";
            bttimkiem.Size = new Size(86, 48);
            bttimkiem.TabIndex = 24;
            bttimkiem.Text = "TÌm Kiếm";
            bttimkiem.UseVisualStyleBackColor = false;
            bttimkiem.Click += bttimkiem_Click;
            // 
            // btxoall
            // 
            btxoall.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btxoall.Location = new Point(788, 312);
            btxoall.Margin = new Padding(3, 4, 3, 4);
            btxoall.Name = "btxoall";
            btxoall.Size = new Size(86, 31);
            btxoall.TabIndex = 25;
            btxoall.Text = "clear all";
            btxoall.UseVisualStyleBackColor = true;
            btxoall.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(906, 448);
            Controls.Add(btxoall);
            Controls.Add(bttimkiem);
            Controls.Add(btxoa);
            Controls.Add(btload);
            Controls.Add(tbtimkiem);
            Controls.Add(btsua);
            Controls.Add(btthem);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(tbten);
            Controls.Add(tbmota);
            Controls.Add(tbgia);
            Controls.Add(tbsoluong);
            Controls.Add(tbma);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbma;
        private TextBox tbsoluong;
        private TextBox tbgia;
        private TextBox tbmota;
        private TextBox tbten;
        private Label label6;
        private Label label5;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
        private Button btthem;
        private Button btsua;
        private TextBox tbtimkiem;
        private Button btload;
        private Button btxoa;
        private Button bttimkiem;
        private Button btxoall;
    }
}
