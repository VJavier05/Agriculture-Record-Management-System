using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agriculture_Record
{
    public partial class Form1 : Form
    {
        private Button currentButton;
        private Form activeForm;
        public static string connectstring = "data source = localhost;port = 3307;username = root;password = 'pass';database = agriculture_database";
        private Forms.Login loginform;
        public Form1(Forms.Login form1)
        {
            InitializeComponent();

            Openchildform(new Forms.Home(this));
            
            this.loginform = form1;
        }

        public string getrole()
        {
            string value = loginform.getuserole;
            return value;
        }

        public void moveimage(object sender)
        {
            Guna2Button b = (Guna2Button)sender;
            imgslide.Location = new Point(b.Location.X + 130, b.Location.Y - 30);
            imgslide.SendToBack();
        }

        public void SetRadioButtonState2(bool isChecked)
        {
            guna2Button2.Checked = isChecked;
        }

        public void SetRadioButtonState3(bool isChecked)
        {
            guna2Button3.Checked = isChecked;
        }

        public void SetRadioButtonState4(bool isChecked)
        {
            guna2Button4.Checked = isChecked;
        }

        public void SetRadioButtonState5(bool isChecked)
        {
            guna2Button5.Checked = isChecked;
        }

        public void SetRadioButtonState6(bool isChecked)
        {
            arch.Checked = isChecked;
        }

        public void SetRadioButtonState7(bool isChecked)
        {
            guna2Button7.Checked = isChecked;
        }


        public void Openchildform(Form childform)
        {
            if (activeForm != null)
            {
                activeForm.Close();

            }

            activeForm = childform;
            childform.TopLevel = false;
            childform.FormBorderStyle = FormBorderStyle.None;
            childform.Dock = DockStyle.Fill;
            this.mainpnl.Controls.Add(childform);
            this.mainpnl.Tag = childform;
            childform.BringToFront();
            childform.Show();

        }
        private void guna2Button2_CheckedChanged(object sender, EventArgs e)
        {
            moveimage(sender);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Home(this));
        }

    

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Exit?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Members());
        }

        private void btnmax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;

            }
        }

        private void btnmin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void guna2Button5_CheckedChanged(object sender, EventArgs e)
        {
            moveimage(sender);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Users());
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            Openchildform(new Forms.Documents());
        }

        public Guna2Button getGuna2Button3
        {
            get { return guna2Button3; }
        }

        private void guna2Button3_CheckedChanged(object sender, EventArgs e)
        {
            moveimage(sender);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.archieve());
        }

        private void guna2Button6_CheckedChanged(object sender, EventArgs e)
        {
            moveimage(sender);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Equipment());
        }

        private void guna2Button6_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Forms.Login f = new Forms.Login();
                f.Show();
                this.Close();
            }
        }

        private void guna2Button6_CheckedChanged_1(object sender, EventArgs e)
        {
            moveimage(sender);
        }

        private void guna2Button6_CheckedChanged_2(object sender, EventArgs e)
        {
            moveimage(sender);

        }

        private void guna2Button7_CheckedChanged(object sender, EventArgs e)
        {
            moveimage(sender);

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Rent_history());

        }

        private void mainpnl_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
