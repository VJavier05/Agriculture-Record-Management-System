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

namespace Agriculture_Record.Forms
{
    public partial class Equipment : Form
    {
        MySqlCommand cm;
        MySqlDataReader dr;

        public Equipment()
        {
            InitializeComponent();
        }
        public void SetPrimaryId(string value)
        {
            primaryid = value;
        }
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Add_Forms.Add_Equipment f = new Add_Forms.Add_Equipment(this);
            f.ShowDialog();
        }

        public void userload()
        {
            MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
            try
            {



                dataGridView1.Rows.Clear();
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

                    dataGridView1.Rows.Add(dr["ID"].ToString(), resizedImage, dr["Name"].ToString(), dr["Model"].ToString(), dr["Type"].ToString(), dr["Status"].ToString(), GetFormattedDate(dr["Date_rented"]), GetFormattedDate1(dr["Date_duration"]), dr["Rented_by"].ToString());

                    counter++;


                    DateTime now = DateTime.Now;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        DateTime dateDuration;

                        if (DateTime.TryParse(row.Cells["Column8"].Value.ToString(), out dateDuration))
                        {
                            //MessageBox.Show(Convert.ToString(dateDuration) + Convert.ToString(now));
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

        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }

      

        private void Equipment_Load(object sender, EventArgs e)
        {
            userload();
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
        private Image ResizeImage(Image originalImage, int width, int height)
        {
            return new Bitmap(originalImage, new Size(width, height));
        }
        private string primaryid;

        public string PrimaryId
        {
            get { return primaryid; }
        }

       


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string colname = dataGridView1.Columns[e.ColumnIndex].Name;
                if (colname == "btnrent")
                {
                    if (dataGridView1.CurrentRow.Cells["Column3"].Value.ToString() == "")
                    {


                        Add_Forms.Edit_equip editequip = new Add_Forms.Edit_equip(this);


                        primaryid = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();

                        editequip.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Someone is renting the equipment", "Equipment Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                }
                if (colname == "btnedit")
                {
                    if (dataGridView1.CurrentRow.Cells["Column3"].Value.ToString() == "")
                    {


                        Add_Forms.Add_Equipment editequip = new Add_Forms.Add_Equipment(this);
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {

                            dbconnect.Open();

                            string query = "SELECT Name, Model, Type, Image,Status FROM equipment WHERE ID = @EquipmentID";

                            using (MySqlCommand cmd = new MySqlCommand(query, dbconnect))
                            {
                                cmd.Parameters.AddWithValue("@EquipmentID", Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value));

                                using (MySqlDataReader dr = cmd.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        byte[] imageData = (byte[])dr["Image"];

                                        // Convert byte array to Image
                                        using (MemoryStream ms = new MemoryStream(imageData))
                                        {
                                            editequip.pictureBox1.Image = Image.FromStream(ms);
                                        }

                                        editequip.txtbxname.Text = dr["Name"].ToString();
                                        editequip.txtbxmodel.Text = dr["Model"].ToString();
                                        editequip.equiptype.Text = dr["Type"].ToString();
                                        editequip.guna2ComboBox1.Text = dr["Status"].ToString();

                                        SetPrimaryId(dataGridView1.CurrentRow.Cells[0].Value.ToString());

                                        editequip.guna2Button2.Visible = false;
                                        editequip.guna2Button1.Visible = true;
                                        editequip.guna2ComboBox1.Visible = true;
                                        editequip.label5.Visible = true;
                                        editequip.lbltitle.Text = "Edit Equipment";
                                        editequip.ShowDialog();
                                    }
                                }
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
                    else
                    {
                        MessageBox.Show("Someone is renting the equipment Edit Fail", "Equipment Function", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }

                }
                if (colname == "btndone")
                {
                    if (MessageBox.Show("Rent Done?", "Rent Function", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        primaryid = this.dataGridView1.CurrentRow.Cells[0].Value.ToString();

                        archiveRent(Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[0].Value.ToString()));


                        try
                        {
                            using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                            {
                                connection.Open();

                                string updateSql = "UPDATE equipment SET Status = @Status, Date_rented = @rented, Date_duration = @dur, Rented_by = @rent WHERE ID = " + Convert.ToInt32(PrimaryId);
                                MySqlCommand insertCommand = new MySqlCommand(updateSql, connection);

                           

                                // Check if the cell is wlang laman
                                if (dataGridView1.CurrentRow.Cells["Column4"].Value != "N/A" ||
                                    dataGridView1.CurrentRow.Cells["Column8"].Value != "N/A")
                                {
                                    insertCommand.Parameters.AddWithValue("@Status", "Available");
                                    insertCommand.Parameters.AddWithValue("@rented", null);
                                    insertCommand.Parameters.AddWithValue("@dur", null);
                                    insertCommand.Parameters.AddWithValue("@rent", "");

                                    insertCommand.ExecuteNonQuery();
                                    connection.Close();

                                    MessageBox.Show("Rent Record archived.", "Equipment Function", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    userload();
                                }
                                else
                                {
                                    MessageBox.Show("No Rented Available", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("An error occurred: " + ex.Message);
                        }

                    }

                }
                //MAKE THIS VISIBLE
                if (colname == "btndel")
                {
                    //delete

                    if (MessageBox.Show("Are you sure You want to Delete this Equipment?", "Delete Equipment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        MySqlConnection dbconnect = new MySqlConnection(Form1.connectstring);
                        try
                        {
                            dbconnect.Open();
                            string deletecmd = "DELETE FROM equipment WHERE ID = " + this.dataGridView1.CurrentRow.Cells[0].Value.ToString();
                            cm = new MySqlCommand(deletecmd, dbconnect);
                            dr = cm.ExecuteReader();


                            userload();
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

        private void guna2ComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedFileType = guna2ComboBox1.SelectedItem.ToString().ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isVisible = false;

                string fileType = row.Cells[5].Value?.ToString().ToLower();

                if (selectedFileType == "all")
                {
                    // Reset visibility when "ALL" is selected
                    isVisible = true;
                }
                else if (fileType.Equals(selectedFileType, StringComparison.OrdinalIgnoreCase))
                {
                    isVisible = true;
                }

                row.Visible = isVisible;
            }
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        public void archiveRent(int fileId)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                {
                    connection.Open();

                    string selectQuery = "SELECT Name, Model, Type,Date_rented,Date_duration,Rented_by FROM equipment WHERE ID = @FileID";
                    using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, connection))
                    {
                        selectCommand.Parameters.AddWithValue("@FileID", fileId);
                        if (dataGridView1.CurrentRow.Cells["Column4"].Value != "N/A" || dataGridView1.CurrentRow.Cells["Column8"].Value != "N/A")
                        {
                            using (MySqlDataReader reader = selectCommand.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string filename = reader.GetString("Name");
                                    string Model = reader.GetString("Model");
                                    string Type = reader.GetString("Type");

                                    DateTime Date_rented = reader.GetDateTime("Date_rented");
                                    DateTime Date_duration = reader.GetDateTime("Date_duration");

                                    string Rented_by = reader.GetString("Rented_by");

                                    reader.Close(); 

                                    string insertQuery = "INSERT INTO record (Name, Model, Type,Date_rented,Date_duration,Rented_by) VALUES (@Name, @Model, @Type,@Date_rented, @Date_duration,@Rented_by)";
                                    using (MySqlCommand insertCommand = new MySqlCommand(insertQuery, connection))
                                    {
                                        insertCommand.Parameters.AddWithValue("@Name", filename);
                                        insertCommand.Parameters.AddWithValue("@Model", Model);
                                        insertCommand.Parameters.AddWithValue("@Type", Type);
                                        insertCommand.Parameters.AddWithValue("@Date_rented", Date_rented);
                                        insertCommand.Parameters.AddWithValue("@Date_duration", Date_duration);
                                        insertCommand.Parameters.AddWithValue("@Rented_by", Rented_by);



                                        insertCommand.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Record not archived.");
                                }
                            }
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
