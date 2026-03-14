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
    public partial class PaymentForm : Form
    {
        LinQClassesDataContext qdb = new LinQClassesDataContext();
        int total;

        //Please be attention for this Variable in Transaction Form
        public PaymentForm(int total)
        {
            InitializeComponent();
            this.total = total;
        }

        // Checking Member
        private void btnCheck_Click(object sender, EventArgs e)
        {
            var a = qdb.Members.Where(x => x.Id == txtId.Text).FirstOrDefault();

            if (a != null)
            {
                btnPay.Enabled = true;
            }
            else
            {
                MessageBox.Show("Data tidak ditemukan");
                btnPay.Enabled = false;
            }
        }

        //load first transaction form
        private void PaymentForm_Load(object sender, EventArgs e)
        {
            lbltotal.Text = total.ToString();
        }

        // Validasi Pembayaran Cash / Card
        private bool validate()
        {
            var a = qdb.Members.Where(x => x.Id == txtId.Text).FirstOrDefault();

            if (a == null)
            {
                MessageBox.Show("There is not member");
                return false;
            }
            else if (rbtn1.Checked == false && rbtn2.Checked == false)
            {
                MessageBox.Show("Please Select Payment method");
                return false;
            }
            else if (rbtn2.Checked && txtCard.Text == string.Empty)
            {
                MessageBox.Show("Card number must be filled");
                return false;
            }
            else if (rbtn2.Checked && !long.TryParse(txtCard.Text, out _))
            {
                MessageBox.Show("Card number must be number");
                return false;
            }
            else if (rbtn2.Checked && txtCard.Text.Length != 16)
            {
                MessageBox.Show("Card number must be 16 digit");
                return false;
            }
            else
            {
                return true;
            }
        }

        // Active/Not Rado Button
        private void iscash()
        {
            if (rbtn1.Checked)
            {
                txtCard.Enabled = false;
            }
            else
            {
                txtCard.Enabled = true;
            }
        }

        //Generate ID Transaction Header
        private string setAutoId()
        {
            var a = qdb.TransactionHeaders.Select(x => x.Id).OrderByDescending(x => x).FirstOrDefault();
            int id = Convert.ToInt32(a.ToString().Substring(6).PadLeft(5, '0')) + 1;
            return DateTime.Now.Year + DateTime.Now.Month.ToString().PadLeft(2, '0') + id.ToString().PadLeft(5, '0');
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                TransactionHeader h = new TransactionHeader();
                h.Id = setAutoId();
                h.EmployeeId = ClassData.id;
                h.MemberId = txtId.Text;
                h.Date = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
                h.PaymentType = rbtn1.Checked ? "CASH" : "CARD";
                h.CardNumber = rbtn1.Checked ? null : txtCard.Text;
                qdb.TransactionHeaders.InsertOnSubmit(h);
                qdb.SubmitChanges();

                foreach (var i in ClassData.products)
                {
                    TransactionDetail d = new TransactionDetail();
                    d.HeaderId = h.Id;
                    d.ProductId = i.id;
                    d.Qty = i.qty;
                    d.Price = i.subtotal;
                    qdb.TransactionDetails.InsertOnSubmit(d);
                    qdb.SubmitChanges();
                    MessageBox.Show("Transaction Success");
                    this.Close();
                }
            }
        }

        private void rbtn1_CheckedChanged(object sender, EventArgs e)
        {
            iscash();
        }
    }
}
