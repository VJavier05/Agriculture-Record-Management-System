using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Agriculture_Record.Add_Forms
{
    public partial class Add_Equipment : Form
    {
        private Forms.Equipment equipform;
        MySqlCommand cm;
        MySqlDataReader dr;
        public Add_Equipment(Forms.Equipment form1)
        {
            InitializeComponent();
            this.equipform = form1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        string filePath, selectedFilter, selectedFileType;

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string combobx = equiptype.Text;
            if (txtbxname.Text == ""|| txtbxmodel.Text == "" || combobx == "")
            {
                MessageBox.Show("Please fill required Info", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                    {
                        connection.Open();
                        DateTime currentDate = DateTime.Now;

                        string formattedDate = currentDate.ToString("yyyy-MM-dd");
                        string insertSql = "INSERT INTO equipment (Name, Image, Model,Date_rented,Date_duration,Type,Status,Rented_by) VALUES (@FileName, @Image, @Model, @Dateadded,@Datedur ,@Type,@Status,@Rented_by)";
                        MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);
                        insertCommand.Parameters.AddWithValue("@FileName", txtbxname.Text);
                        insertCommand.Parameters.AddWithValue("@Image", File.ReadAllBytes(filePath));
                        insertCommand.Parameters.AddWithValue("@Model", txtbxmodel.Text);
                        insertCommand.Parameters.AddWithValue("@Dateadded", null);
                        insertCommand.Parameters.AddWithValue("@Datedur", null);

                        insertCommand.Parameters.AddWithValue("@Type", equiptype.Text);
                        insertCommand.Parameters.AddWithValue("@Status", "Available");
                        insertCommand.Parameters.AddWithValue("@Rented_by", "");
                        insertCommand.ExecuteNonQuery();
                        connection.Close();
                    }

                    MessageBox.Show("Equipment saved successfully.", "Equipment Function", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    equipform.guna2ComboBox1.SelectedIndex = 0;
                    userload();
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnbrowse_Click(object sender, EventArgs e)
        {
            try
            {

                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "JPEG Files (*.jpg; *.jpeg)|*.jpg;*.jpeg|PNG Files (*.png)|*.png";
                    openFileDialog.FilterIndex = 1;  

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        filePath = openFileDialog.FileName;
                        selectedFilter = openFileDialog.Filter;
                        selectedFileType = openFileDialog.SafeFileName.Substring(openFileDialog.SafeFileName.LastIndexOf('.') + 1);



                        //txtbxfilename.Text = Path.GetFileName(filePath);
                        pictureBox1.Image = Image.FromFile(filePath);



                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                MySqlConnection connection = new MySqlConnection(Form1.connectstring);
                connection.Close();
            }
        }
        private Image ResizeImage(Image originalImage, int width, int height)
        {
            return new Bitmap(originalImage, new Size(width, height));
        }

        public void userload()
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
                }

                equipform.lblcount.Text = counter.ToString();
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

        private void Add_Equipment_Load(object sender, EventArgs e)
        {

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

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string combobx = equiptype.Text;
            if (txtbxname.Text == "" || txtbxmodel.Text == "" || combobx == "")
            {
                MessageBox.Show("Please fill required Info", "System Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            else
            {
                try
                {
                    using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
                    {
                        connection.Open();

                        using (MemoryStream ms = new MemoryStream())
                        {
                            using (Bitmap bmp = new Bitmap(pictureBox1.Image))
                            {
                                bmp.Save(ms, ImageFormat.Jpeg);
                                byte[] imageBytes = ms.ToArray();

                                string updateSql = "UPDATE equipment SET Image = @Image, Name = @FileName, Model = @Model, Type = @Type, Status = @Status WHERE ID = " + Convert.ToInt32(equipform.PrimaryId);
                                MySqlCommand insertCommand = new MySqlCommand(updateSql, connection);
                                insertCommand.Parameters.AddWithValue("@Image", imageBytes);
                                insertCommand.Parameters.AddWithValue("@FileName", txtbxname.Text);
                                insertCommand.Parameters.AddWithValue("@Model", txtbxmodel.Text);
                                insertCommand.Parameters.AddWithValue("@Type", equiptype.Text);
                                insertCommand.Parameters.AddWithValue("@Status", guna2ComboBox1.Text);
                                insertCommand.ExecuteNonQuery();
                                connection.Close();
                            }
                        }
                        MessageBox.Show("Equipment Edit successfully.", "Equipment Function", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        equipform.guna2ComboBox1.SelectedIndex = 0;
                        userload();
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                   
                }



             

            }
        }

        // Method to convert byte array to Image
        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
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

        public byte[] ImageToByteArray(Image image)
{
    using (MemoryStream ms = new MemoryStream())
    {
        if (image.RawFormat.Equals(ImageFormat.Jpeg) || image.RawFormat.Equals(ImageFormat.Png) ||
            image.RawFormat.Equals(ImageFormat.Bmp))
        {
            image.Save(ms, ImageFormat.Jpeg);
        }
        else
        {
            image.Save(ms, image.RawFormat);
        }

        return ms.ToArray();
    }
}
    }
}
