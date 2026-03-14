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
    public partial class TransactionForm : Form
    {
        public TransactionForm()
        {
            InitializeComponent();
        }

        //Connection Linq & Database
        LinQClassesDataContext db = new LinQClassesDataContext();
        int rowatas = -1;
        int rowbawah = -1;

        // Load Datagrid Product
        private void loadproducts()
        {
            dgvProduct.Rows.Clear();

            var a = db.Products.Where(x => x.Name.Contains(txtSearch.Text) || x.Id.Contains(txtSearch.Text));
            //dgvProduct.DataSource = a;

            foreach (var x in a)
            {
                dgvProduct.Rows.Add(x.Id, x.Name, x.Specification, x.Price, x.ImagePath);
            }
        }

        // Add Purchase transaction
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text == "Add")
            {
                if (rowatas != -1)
                {
                    if (!int.TryParse(txtQty.Text, out _))
                    {
                        MessageBox.Show("Silahkan isi dengan Angka");
                    }
                    else if (txtQty.Text == string.Empty)
                    {
                        MessageBox.Show("Tidak boleh Kosong");
                    }
                    else if (Convert.ToInt32(txtQty.Text) <= 0)
                    {
                        MessageBox.Show("harus Lebih Besar dari 0");
                    }
                    else
                    {
                        adddata();
                        tbclear();
                        loadbtn();

                    }
                }
            }
            else
            {
                dgvPurchase.Rows[rowbawah].Cells[2].Value = txtQty.Text;
                dgvPurchase.Rows[rowbawah].Cells[4].Value = Convert.ToInt32(txtQty.Text) * Convert.ToInt32(txtPrice.Text);
                tbclear();
                loadbtn();
            }
            loadtotal();
        }

        // Disable/Enable Button transaction
        public void loadbtn()
        {
            if (rowatas != -1)
            {
                btnAdd.Enabled = true;
                txtQty.Enabled = true;
            }
            else
            {
                btnAdd.Enabled = false;
                txtQty.Enabled = false;
            }

            if (rowbawah != -1)
            {
                btnRemove.Enabled = true;
                txtQty.Enabled = true;
            }
            else
            {
                btnRemove.Enabled = false;
            }

            if (dgvPurchase.Rows.Count != 0)
            {
                btnBayar.Enabled = true;
            }
            else
            {
                btnBayar.Enabled = false;
            }
        }

        // Load Form First
        private void TransactionForm_Load(object sender, EventArgs e)
        {
            loadproducts();
            loadbtn();
        }

        //Choose Product for Purchasing
        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnAdd.Text = "Add";
            rowatas = e.RowIndex;
            rowbawah = -1;
            if (rowatas != -1)
            {
                txtId.Text = dgvProduct.Rows[rowatas].Cells[0].Value.ToString();

                txtPrice.Text = dgvProduct.Rows[rowatas].Cells[3].Value.ToString();
            }
            loadbtn();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadproducts();
        }

        // Add transaction to Purchase
        private void adddata()
        {
            bool a = false;

            for (int i = 0; i < dgvPurchase.Rows.Count; i++)
            {
                if (txtId.Text == dgvProduct.Rows[i].Cells[0].Value.ToString())
                {
                    a = true;
                    dgvPurchase.Rows[i].Cells[2].Value = Convert.ToInt32(dgvPurchase.Rows[i].Cells[2].Value) + Convert.ToInt32(txtQty.Text);
                    dgvPurchase.Rows[i].Cells[4].Value = Convert.ToInt32(dgvPurchase.Rows[i].Cells[2].Value) * Convert.ToInt32(dgvPurchase.Rows[i].Cells[3].Value);
                }
            }

            if (!a)
            {
                dgvPurchase.Rows.Add(txtId.Text, dgvProduct.Rows[rowatas].Cells[1].Value.ToString(), txtQty.Text, txtPrice.Text, Convert.ToInt32(txtQty.Text) * Convert.ToInt32(txtPrice.Text));
            }
        }

        // Clear TextBox
        private void tbclear()
        {
            txtId.Clear();
            txtQty.Clear();
            txtPrice.Clear();
            rowatas = -1;
            rowbawah = -1;
        }
        // Total transaksi
        private void loadtotal()
        {
            int total = 0;
            for (int i = 0; i < dgvPurchase.Rows.Count; i++)
            {
                total = total + Convert.ToInt32(dgvPurchase.Rows[i].Cells[4].Value);
            }
            lblBayar.Text = total.ToString();
        }

        // When Edit/Delete Action in Purachse Data Grid
        private void dgvPurchase_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnAdd.Text = "Edit";
            rowbawah = e.RowIndex;
            rowatas = -1;
            if (rowbawah != -1)
            {
                txtId.Text = dgvPurchase.Rows[rowbawah].Cells[0].Value.ToString();
                txtQty.Text = dgvPurchase.Rows[rowbawah].Cells[2].Value.ToString();
                txtPrice.Text = dgvPurchase.Rows[rowbawah].Cells[3].Value.ToString();

            }
            btnAdd.Enabled = true;
            btnRemove.Enabled = true;
            txtQty.Enabled = true;
        }

        // Remove transaction in dgvPurchase
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (rowbawah != -1)
            {
                dgvPurchase.Rows.RemoveAt(rowbawah);
                rowbawah = -1;
                loadbtn();
                tbclear();
            }
        }

        // Save Transaction to Payment form
        private void btnBayar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvPurchase.Rows.Count; i++)
            {
                ClassData.products.Add(new product { id = dgvPurchase.Rows[i].Cells[0].Value.ToString(), qty = Convert.ToInt32(dgvPurchase.Rows[i].Cells[2].Value), subtotal = Convert.ToInt32(dgvPurchase.Rows[i].Cells[4].Value) });
            }

            //must be filled public PaymentForm(int total) in PaymentForm
            PaymentForm paymentform = new PaymentForm(Convert.ToInt32(lblBayar.Text));
            paymentform.ShowDialog();
        }
    }
}
