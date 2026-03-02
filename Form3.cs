using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp26
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //get user name and password from the textbox, remove extra space
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            // check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password");
                    return; //stop the login process/ program
            }
            //create database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open();//Open database
                //SQL Query to count matching username and password
                string query = "SELECT COUNT (*) FROM users WHERE " +
                               "username=@username AND password=@paswword";
                //Create the SQL command and store to the variable name cmd
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                // Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute cmd and get the result using the variable count
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // Release command resources
                //if 1 record found, successful login
                if (count == 1)
                {
                    //Success Login
                    MessageBox.Show("Login Successful");
                    //Open Dashboard
                    Form2 dashboard = new Form2();
                    dashboard.Show();
                    this.Hide();
                }
            }
            catch (Exception ex) 
            {
                // if error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        } 
    }

}
