using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Agriculture_Record.Add_Forms
{
    public partial class Edit_equip : Form
    {
        private Forms.Equipment equipform;
        MySqlCommand cm;
        MySqlDataReader dr;
        public Edit_equip(Forms.Equipment form1)
        {
            InitializeComponent();
            guna2DateTimePicker1.Value = DateTime.Now;

            this.equipform = form1;
        }

        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {
          
                dbconnect.Open();
                cm = new MySqlCommand("SELECT Last_Name,First_Name FROM Members", dbconnect);
                dr = cm.ExecuteReader();
                while (dr.Read())
                {


                    string item1 = dr["Last_Name"].ToString();
                    string item2 = dr["First_Name"].ToString();
                    string itemname = item1 +" " +item2;

                    txtbxname.Items.Add(itemname);
                
              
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


        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (txtbxname.Text == "")
            {
                MessageBox.Show("Please Select the Member", "Rent Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                DateTime currentDate = DateTime.Now;

                string formattedDate = currentDate.ToString("yyyy-MM-dd");
                DateTime end = guna2DateTimePicker1.Value;
                string formattedend = end.ToString("yyyy-MM-dd HH:mm:ss");

       
                string adduser = "UPDATE equipment SET Date_rented ='" + formattedDate + "',Status = '"+ "Rented" +" ',Date_duration ='" + formattedend + "',Rented_by = '" + txtbxname.Text + "'  WHERE ID = " + Convert.ToInt32(equipform.PrimaryId);

                executeQuery(adduser, "Edit successful", "Edit Message");

                loadrecord();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Edit_equip_Load(object sender, EventArgs e)
        {
            userload();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        MySqlConnection databaseconnection = new MySqlConnection(Form1.connectstring);
        public void executeQuery(string query, string Mess1, string mess2)
        {
            try
            {

                MySqlCommand Commanddatabase = new MySqlCommand(query, databaseconnection);

                databaseconnection.Open();

                if (Commanddatabase.ExecuteNonQuery() == 1)
                {
                    //MessageBox.Show("Query Executed");
                    MessageBox.Show(Mess1, "Member Function", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    //MessageBox.Show("Query Not Executed");
                    MessageBox.Show(mess2, "Member Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                databaseconnection.Close();
            }
        }

             public void loadrecord()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {
                equipform.dataGridView1.Rows.Clear();
                dbconnect.Open();
                cm = new MySqlCommand("SELECT * FROM equipment", dbconnect);
                dr = cm.ExecuteReader();
                int counter = 0;
                while (dr.Read())
                {
                    byte[] imageData = (byte[])dr["Image"];

                    // Convert byte array to Image
                    Image image = ByteArrayToImage(imageData);

                    Image resizedImage = ResizeImage(image, 50, 50);


                    //MessageBox.Show(GetFormattedDate(dr["Date_rented"]));
      
                    equipform.dataGridView1.Rows.Add(dr["ID"].ToString(), resizedImage, dr["Name"].ToString(), dr["Model"].ToString(), dr["Type"].ToString(), dr["Status"].ToString(), GetFormattedDate(dr["Date_rented"]), GetFormattedDate1(dr["Date_duration"]), dr["Rented_by"].ToString());

                    counter++;


                    DateTime now = DateTime.Now;

                    foreach (DataGridViewRow row in equipform.dataGridView1.Rows)
                    {
                        DateTime dateDuration;

                        if (DateTime.TryParse(row.Cells["Column8"].Value.ToString(), out dateDuration))
                        {
                            if (dateDuration < now)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    if (cell.OwningColumn.Name != "Column7" && cell.OwningColumn.Name != "btnedit" && cell.OwningColumn.Name != "btnrent" && cell.OwningColumn.Name != "btndone")
                                    {
                                        cell.Style.BackColor = Color.Red;
                                        cell.Style.ForeColor = Color.White;

                                    }
                                }
                            }
                        }
                    }

                    equipform.lblcount.Text = counter.ToString();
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
        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

        private Image ResizeImage(Image originalImage, int width, int height)
        {
            return new Bitmap(originalImage, new Size(width, height));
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

        private void txtbxname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
