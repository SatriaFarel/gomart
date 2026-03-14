using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gomart
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        LinQClassesDataContext qdb = new LinQClassesDataContext();
        private void btnLogin_Click(object sender, EventArgs e)
        {
            var build = new StringBuilder();
            var sha256 = new SHA256CryptoServiceProvider();
            var bytes = sha256.ComputeHash(new UTF8Encoding().GetBytes(txtPass.Text));
            for (int i = 0; i < bytes.Length; i++)
            {
                build.Append(bytes[i].ToString("x2"));
            }

            var a = qdb.Employees.Where(x => x.Email == txtEmail.Text && x.Password == build.ToString()).FirstOrDefault();
            if (a == null)
            {
                MessageBox.Show("Email atau Password salah, silahkan coba sekali lagi");
            }
            else
            {
                ClassData.id = a.Id;
                ClassData.position = a.PositionId;
                MainFom Form = new MainFom();
                Form.Show();
                this.Hide();

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
