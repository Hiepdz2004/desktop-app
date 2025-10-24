namespace De_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void hienthi()
        {
            using (var context = new SanPhamDBcontext())
            {
                var listSP = context.sanphams.ToList();
                dataGridView1.DataSource = listSP;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            hienthi();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int t = dataGridView1.CurrentCell.RowIndex;
            tbma.Text = dataGridView1.Rows[t].Cells[0].Value.ToString();
            tbten.Text = dataGridView1.Rows[t].Cells[1].Value.ToString();
            tbgia.Text = dataGridView1.Rows[t].Cells[2].Value.ToString();
            tbsoluong.Text = dataGridView1.Rows[t].Cells[3].Value.ToString();
            tbmota.Text = dataGridView1.Rows[t].Cells[4].Value.ToString();
        }

        private void btthem_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu trống trước
                if (string.IsNullOrWhiteSpace(tbten.Text) ||
                    string.IsNullOrWhiteSpace(tbgia.Text) ||
                    string.IsNullOrWhiteSpace(tbsoluong.Text) ||
                    string.IsNullOrWhiteSpace(tbmota.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Thử parse các kiểu dữ liệu yêu cầu, nếu có lỗi sẽ bị bắt ở catch
                var ThemSP = new SanPham()
                {
                    TenSP = tbten.Text,
                    Gia = float.Parse(tbgia.Text),
                    SL = int.Parse(tbsoluong.Text),
                    mota = tbmota.Text,
                };

                // Sử dụng context để thêm dữ liệu
                using (var context = new SanPhamDBcontext())
                {
                    context.sanphams.Add(ThemSP);
                    context.SaveChanges();
                    hienthi();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Thông tin nhập vào không đúng định dạng!", "Lỗi Nhập Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);	
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btsua_Click(object sender, EventArgs e)
        {
            using (var context = new SanPhamDBcontext())
            {
                var SuaSP = context.sanphams.Find(int.Parse(tbma.Text));
                if (SuaSP != null)
                {
                    SuaSP.TenSP = tbten.Text;
                    SuaSP.Gia = float.Parse(tbgia.Text);
                    SuaSP.SL = int.Parse(tbsoluong.Text);
                    SuaSP.mota = tbmota.Text;
                    context.SaveChanges();
                    hienthi();
                }
            }
        }

        private void btxoa_Click(object sender, EventArgs e)
        {
            using (var context = new SanPhamDBcontext())
            {
                var XoaSP = context.sanphams.Find(int.Parse(tbma.Text));
                if (XoaSP != null)
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Xác nhận",
MessageBoxButtons.YesNo) == DialogResult.Yes)
                    context.sanphams.Remove(XoaSP);
                    context.SaveChanges();
                    hienthi();
                
            };
        }

        private void btload_Click(object sender, EventArgs e)
        {
            hienthi();
        }

        private void bttimkiem_Click(object sender, EventArgs e)
        {
            using (var context = new SanPhamDBcontext())
            {
                var XoaSP = context.sanphams.Where(t => t.TenSP.Contains(tbtimkiem.Text)).ToList();

                dataGridView1.DataSource = XoaSP;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using(var context = new SanPhamDBcontext())
            {
                var listall = context.sanphams.ToList();
                foreach (var item in listall)
                {
                    context.sanphams.Remove(item);
                }
                context.SaveChanges();
                hienthi();

            }
        }
    }
}
