using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Agriculture_Record.Forms
{
    public partial class Users : Form
    {
        MySqlCommand cm;
        MySqlDataReader dr;
        public Users()
        {
            InitializeComponent();
            loadrecord();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Add_Forms.Add_Users f = new Add_Forms.Add_Users(this);
            f.ShowDialog();
        }

        public void loadrecord()
        {

            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);

            try
            {
                dataGridView1.Rows.Clear();
                dbconnect.Open();

                MySqlCommand cm;

                if (comboBox1.Text == "SHOW ADMINS")
                {
                    cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 1", dbconnect);
                    using (MySqlDataReader dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());
                        }
                    }

                    dataGridView1.Columns["btndel"].Visible = false;
                }
                else if (comboBox1.Text == "SHOW USERS")
                {
                    cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 2", dbconnect);
                    using (MySqlDataReader dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());
                        }
                    }

                    dataGridView1.Columns["btnuseredit"].Visible = true;
                    dataGridView1.Columns["btndel"].Visible = true;
                }

                using (MySqlCommand cm2 = new MySqlCommand("SELECT COUNT(*) FROM users", dbconnect))
                {
                    int userCount = Convert.ToInt32(cm2.ExecuteScalar());
                    lblcount.Text = Convert.ToString(userCount);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                dbconnect.Close();
            }   
        }

        private void Users_Load(object sender, EventArgs e)
        {
            loadrecord();
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {

                dataGridView1.Rows.Clear();
                dbconnect.Open();

                if (comboBox1.Text == "SHOW ADMINS")
                {
                    cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 1", dbconnect);
                    dr = cm.ExecuteReader();
                    while (dr.Read())
                    {

                        dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());

                    }

                    this.dataGridView1.Columns["btndel"].Visible = false;

                }
                else if (comboBox1.Text == "SHOW USERS")
                {
                    cm = new MySqlCommand("SELECT * FROM users WHERE user_role = 2", dbconnect);
                    dr = cm.ExecuteReader();
                    while (dr.Read())
                    {
                        dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Password"].ToString(), dr["Email"].ToString());
                    }
                    this.dataGridView1.Columns["btnuseredit"].Visible = true;
                    this.dataGridView1.Columns["btndel"].Visible = true;
                }





            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                dbconnect.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isVisible = false;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchQuery))
                    {
                        isVisible = true;
                        break;
                    }
                }
                row.Visible = isVisible;
            }
        }
        private string primaryid;
        public void SetPrimaryId(string value)
        {
            primaryid = value;
        }

        public string PrimaryId
        {
            get { return primaryid; }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string colname = dataGridView1.Columns[e.ColumnIndex].Name;

                if (colname == "btnuseredit")
                {
                    //edit 

                    int selectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    Add_Forms.Edit_Username editmember = new Add_Forms.Edit_Username(this);

                    editmember.txtbxname.Text = this.dataGridView1.CurrentRow.Cells[1].Value.ToString();
                    editmember.txtbxcontact.Text = this.dataGridView1.CurrentRow.Cells[3].Value.ToString();
                    SetPrimaryId(dataGridView1.CurrentRow.Cells[0].Value.ToString());


                    editmember.ShowDialog();



                }
                if (colname == "btndel")
                {
                    //delete

                    if (MessageBox.Show("Are you sure You want to Delete this Member?", "Delete Member", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {
                            dbconnect.Open();
                            string deletecmd = "DELETE FROM users WHERE ID = " + this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            cm = new MySqlCommand(deletecmd, dbconnect);
                            dr = cm.ExecuteReader();


                            if(comboBox1.Text == "SHOW ADMINS")
                            {

                                
                            }
                            loadrecord();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                        finally
                        {
                            dbconnect.Close();
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
