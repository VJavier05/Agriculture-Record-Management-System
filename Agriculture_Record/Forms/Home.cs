using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data;
using System.Linq;
using System.Globalization;
using System.Drawing;

namespace Agriculture_Record.Forms
{
    public partial class Home : Form
    {

        private Form activeForm;
        private Form1 userhome;

        public Home(Form1 form1)
        {
            InitializeComponent();
            this.userhome = form1;
            //control para sa combobox sa graph
            comboBoxYear.SelectedIndexChanged += guna2ComboBox1_SelectedIndexChanged;

            for (int year = 2020; year <= DateTime.Now.Year; year++)
            {
                comboBoxYear.Items.Add(year.ToString());
            }

            comboBoxYear.SelectedItem = DateTime.Now.Year.ToString();
            LoadDoughnutChartData();


        }

        private void LoadDoughnutChartData()
        {
            //Gamiting ung method para makuha ung count
            int rentedCount = GetStatusCount("Rented");
            int availableCount = GetStatusCount("Available");
            int maintenanceCount = GetStatusCount("Maintenance");

            //ipasok dun sa graph
            BindDoughnutChart(rentedCount, availableCount, maintenanceCount);
        }

        private int GetStatusCount(string status)
        {
            using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
            {
                connection.Open();

                string query = "SELECT COUNT(*) AS Count FROM equipment WHERE Status = @Status";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Status", status);

  
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        private void BindDoughnutChart(int rentedCount, int availableCount, int maintenanceCount)
        {
            chart2.Series.Clear();
            
            //Setup para sa chart
            Series series = new Series("Equipment Status");
            series.IsValueShownAsLabel = true;
            series.LabelForeColor = Color.White;
            series.Font = new Font("Arial", 12, FontStyle.Bold);

            // Check if may value per category
            if (rentedCount > 0)
            {
                series.Points.AddXY("Rented", rentedCount);
            }

            if (availableCount > 0)
            {
                series.Points.AddXY("Available", availableCount);
            }

            if (maintenanceCount > 0)
            {
                series.Points.AddXY("Maintenance", maintenanceCount);
            }

          
            series.ChartType = SeriesChartType.Doughnut;

            // Add sa chart
            chart2.Series.Add(series);
        }



        //gamit pang load ng data to chart
        private void LoadChartData()
        {
            int selectedYear = int.Parse(comboBoxYear.SelectedItem.ToString());


            // Fetch data from the database
            DataTable dataTable = GetDataFromDatabase(selectedYear);

            // Process data
            DataTable chartData = ProcessData(dataTable);

            // Bind data to chart
            BindDataToChart(chartData);
        }

        //kukunin ung data galing sa dabase
        private DataTable GetDataFromDatabase(int selectedYear)
        {
            using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
            {
                connection.Open();

                string query = "SELECT Date_Registered FROM members WHERE YEAR(Date_Registered) = @Year";
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Year", selectedYear);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        //pinifilter ung mga months 
        private DataTable ProcessData(DataTable rawData)
        {
            // Nag create ng Datatable para sa months
            DataTable allMonths = new DataTable();
            allMonths.Columns.Add("Month", typeof(int));

            // so month 1 to 12
            for (int i = 1; i <= 12; i++)
            {
                DataRow row = allMonths.NewRow();
                row["Month"] = i;
                allMonths.Rows.Add(row);
            }

            // Merge the original data with the full list of months
            DataTable mergedData = new DataTable();
            mergedData.Merge(allMonths);
            mergedData.Merge(rawData);

            // Process each row and extract the month
            foreach (DataRow row in mergedData.Rows)
            {
                // Check for null
                if (row["Date_Registered"] != DBNull.Value)
                {
                    DateTime dateRegistered = Convert.ToDateTime(row["Date_Registered"]);
                    row["Month"] = dateRegistered.Month;
                }
                else
                {
               
                    row["Month"] = -1;
                }
            }

            var result = mergedData.AsEnumerable()
                .GroupBy(r => r.Field<int>("Month"))
                .Select(g => new
                {
                    Month = g.Key,
                    Count = g.Count()
                });

            // Create a new DataTable for chart data
            DataTable chartData = new DataTable();
            chartData.Columns.Add("Month", typeof(string));
            chartData.Columns.Add("Count", typeof(int));

            // Populate the chart data DataTable for all 12 months
            for (int i = 1; i <= 12; i++)
            {
                var item = result.FirstOrDefault(r => r.Month == i);
                chartData.Rows.Add(CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(i), item?.Count ?? 0);
            }

            return chartData;
        }

        private void BindDataToChart(DataTable chartData)
        {
            chart1.Series.Clear();

            // Add a series with Spline chart type
            Series series = new Series("Month Registered");
            series.ChartType = SeriesChartType.Spline;

            // Set spline properties
            series.BorderWidth = 3;

            // Add a marker with circle style and size 8
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;

            // Set data binding
            series.XValueMember = "Month";
            series.YValueMembers = "Count";

            // Add the series to the chart
            chart1.Series.Add(series);

            // Set the data source
            chart1.DataSource = chartData;

            // Optionally, set the axis labels
            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Number;
            chart1.ChartAreas[0].AxisX.LabelStyle.Format = "N0";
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
            userhome.mainpnl.Controls.Add(childform);
            userhome.mainpnl.Tag = childform;
            childform.BringToFront();
            childform.Show();

        }


        public void Openchildform2(Form childform, Forms.Login form1)
        {
            if (activeForm != null)
            {
                activeForm.Close();

            }

            activeForm = childform;
            childform.TopLevel = false;
            childform.FormBorderStyle = FormBorderStyle.None;
            childform.Dock = DockStyle.Fill;
            userhome.mainpnl.Controls.Add(childform);
            userhome.mainpnl.Tag = childform;
            childform.BringToFront();
            childform.Show();

        }

       
        private void Home_Load(object sender, System.EventArgs e)
        {
            //here

            using (MySqlConnection connection = new MySqlConnection(Form1.connectstring))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM file";
                    string querysk = "SELECT COUNT(*) FROM archieve";
                    string querytrans = "SELECT COUNT(*) FROM members";
                    string querytrans2 = "SELECT COUNT(*) FROM users";
                    string queryinvent = "SELECT COUNT(*) FROM equipment";
                    string queryrecord = "SELECT COUNT(*) FROM record";



                    MySqlCommand command = new MySqlCommand(query, connection);
                    MySqlCommand command2 = new MySqlCommand(querysk, connection);
                    MySqlCommand command3 = new MySqlCommand(querytrans, connection);
                    MySqlCommand command4 = new MySqlCommand(querytrans2, connection);
                    MySqlCommand command5 = new MySqlCommand(queryinvent, connection);
                    MySqlCommand command6 = new MySqlCommand(queryrecord, connection);



                    int userCount = Convert.ToInt32(command.ExecuteScalar());
                    int userCount2 = Convert.ToInt32(command2.ExecuteScalar());
                    int userCount3 = Convert.ToInt32(command3.ExecuteScalar());
                    int userCount4 = Convert.ToInt32(command4.ExecuteScalar());
                    int userCount5 = Convert.ToInt32(command5.ExecuteScalar());
                    int userCount6 = Convert.ToInt32(command6.ExecuteScalar());



                    label8.Text = Convert.ToString(userCount);
                    label4.Text = Convert.ToString(userCount2);
                    label10.Text = Convert.ToString(userCount3);
                    label14.Text = Convert.ToString(userCount4);
                    label11.Text = Convert.ToString(userCount5);
                    label16.Text = Convert.ToString(userCount6);




                    lbluser.Text = Login.username;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            string role = userhome.getrole();
            if (role == "1")
            {
                lblrole.Text = "Admin:";
     
            }
            else
            {
                lblrole.Text = "User:";
                guna2CustomGradientPanel5.Visible = false;
                userhome.guna2Button5.Visible = false;
            }

        }

        private void guna2CustomGradientPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Openchildform(new Forms.Rent_history());
            userhome.moveimage(userhome.guna2Button7);
            userhome.SetRadioButtonState7(true);
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartData();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }
}
