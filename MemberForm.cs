using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gomart
{
    public partial class MemberForm : Form
    {
        public MemberForm()
        {
            InitializeComponent();
        }

        LinQClassesDataContext xdb = new LinQClassesDataContext();
        int row = -1;
        bool isAdd = false;
        
        // Load Data Grid View for Member transaction
        private void loadDgv()
        {
            var a = xdb.Members.Where(x => x.Name.Contains(txtSearch.Text) || x.Email.Contains(txtSearch.Text) || x.PhoneNumber.Contains(txtSearch.Text)).ToList();
            dgvMember.DataSource = a;
        }

        //Clear Textbox
        private void txtClear()
        {
            txtId.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
        }



        // Function ini digunakan untuk Generate ID ( M-Year-noUrut )
        private void setAutoID(TextBox b)
        {
            var a = xdb.Members.Select(x => x.Id).OrderByDescending(x => x).FirstOrDefault();
            int id = Convert.ToInt32(a.ToString().Substring(5).PadLeft(5, '0')) + 1;
            b.Text = "M" + DateTime.Now.Year + id.ToString().PadLeft(5, '0');
        }

        // Generate ID di Member saat Insert Button Action
        private void btnInsert_Click(object sender, EventArgs e)
        {
            setAutoID(txtId);
        }

        // First Load Member Form Transaction
        private void MemberForm_Load(object sender, EventArgs e)
        {
            loadDgv();
        }

        // Search Textbox base On Data Grid View
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadDgv();
        }

        // Double Click to insert textbox field transaction 
        private void dgvMember_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            row = e.RowIndex;
            if (row != -1)
            {
                txtId.Text = dgvMember.Rows[row].Cells[0].Value.ToString();
                txtName.Text = dgvMember.Rows[row].Cells[1].Value.ToString();
                txtEmail.Text = dgvMember.Rows[row].Cells[2].Value.ToString();
                txtPhone.Text = dgvMember.Rows[row].Cells[3].Value.ToString();
            }
        }

        //Update Transaction
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var mb = xdb.Members.Where(x => x.Id.Equals(dgvMember.Rows[row].Cells[0].Value)).FirstOrDefault();
            mb.Name = txtName.Text;
            mb.Email = txtEmail.Text;
            mb.PhoneNumber = txtPhone.Text;
            xdb.SubmitChanges();
            MessageBox.Show("Update Berhasil");
            txtClear();
            loadDgv();
        }

        //Delete Transaction
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dg = MessageBox.Show("Apakah Anda yakin ingin mendelete transaksi ini ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dg == DialogResult.Yes)
            {
                var a = xdb.Members.Where(x => x.Id.Equals(dgvMember.Rows[row].Cells[0].Value)).FirstOrDefault();
                xdb.Members.DeleteOnSubmit(a);
                xdb.SubmitChanges();
                MessageBox.Show("Delete berhasil");
                loadDgv();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var mb = new Member();
            mb.Id = txtId.Text;
            mb.Name = txtName.Text;
            mb.Email = txtEmail.Text;
            mb.PhoneNumber = txtPhone.Text;

            xdb.Members.InsertOnSubmit(mb);
            xdb.SubmitChanges();
            MessageBox.Show("Data Berhasil Disimpan");
            txtClear();
            loadDgv();
        }
    }
}
