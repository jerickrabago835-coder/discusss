using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace form1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbCourse.Items.AddRange(new string[] { "ACT", "BSOA", "HM",});
            cmbSection.Items.AddRange(new string[] { "CT-1A", "ACT-1B", "ACT-1C",});
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string Firstname = txtFirstname.Text.Trim();
            string Lastname = txtLastname.Text.Trim();
            string course = cmbCourse.SelectedItem?.ToString();
            string section = cmbSection.SelectedItem?.ToString();
            int age = 0;


            //validation
            if (string.IsNullOrEmpty(txtFirstname.Text))
            {
                MessageBox.Show("Please enter firstname");
            }
            else if (string.IsNullOrEmpty(txtLastname.Text))
            {
                MessageBox.Show("Please enter lastname");
            }
            else if (string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Please enter course");
            }
            else if (string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please enter section");
            }
            //validate if txtAge is pure number or not
            else if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Please enter valid number");
            }
            else
            {
                DBConnect db = new DBConnect();
                try
                {
                    //process all codes
                    db.open();

                    string query = "INSERT INTO student_list (First_name, Last_name, Course, Section, Age)";
                    query += " VALUES (@First_name, @Last_name, @Course, @Section, @age)";
                    

                    //it will make our query
                    MySql.Data.MySqlClient.MySqlCommand cmd =
                        new MySql.Data.MySqlClient.MySqlCommand(query, 
                        db.Connection);

                    cmd.Parameters.AddWithValue("@First_name", Firstname);
                    cmd.Parameters.AddWithValue("@Last_name", Firstname);
                    cmd.Parameters.AddWithValue("@Course", Firstname);
                    cmd.Parameters.AddWithValue("@Section", Firstname);
                    cmd.Parameters.AddWithValue("@Age", Firstname);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("BUENO");
                }
                catch (Exception ex)
                {
                    //something went wrong
                }
                finally
                {
                    //closing data base
                    db.close();
                }
            }
        }
    }
}
