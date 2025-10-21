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
    public partial class Rent_history : Form
    {

        MySqlCommand cm;
        MySqlDataReader dr;
        public Rent_history()
        {
            InitializeComponent();
            userload();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private string GetFormattedDate(object dateObject)
        {
            if (dateObject == DBNull.Value)
            {
                return "N/A";
            }
            else
            {
                return DateTime.Parse(dateObject.ToString()).ToShortDateString();
            }
        }
        private string GetFormattedDate1(object dateObject)
        {
            if (dateObject == DBNull.Value)
            {
                return "N/A";
            }
            else
            {
                return DateTime.Parse(dateObject.ToString()).ToString("g");
            }
        }
        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {



                dataGridView1.Rows.Clear();
                dbconnect.Open();
                cm = new MySqlCommand("SELECT * FROM record", dbconnect);
                dr = cm.ExecuteReader();
                int counter = 0;
                while (dr.Read())
                {



                    //MessageBox.Show(GetFormattedDate(dr["Date_rented"]));
                    dataGridView1.Rows.Add(dr["ID"].ToString(), dr["Name"].ToString(), dr["Model"].ToString(), dr["Type"].ToString(), GetFormattedDate(dr["Date_rented"]), GetFormattedDate1(dr["Date_duration"]), dr["Rented_by"].ToString());

                    counter++;

                }

                lblcount.Text = counter.ToString();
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
    }
}
