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
    public partial class MainFom : Form
    {
        public MainFom()
        {
            InitializeComponent();
        }

        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MemberForm member = new MemberForm();
            member.MdiParent = this;
            member.Show();
        }

        private void purchasingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TransactionForm member = new TransactionForm();
            member.MdiParent = this;
            member.Show();
        }
    }
}
