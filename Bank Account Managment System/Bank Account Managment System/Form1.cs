using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bank_Account_Managment_System
{
    public partial class Form1 : Form
    {
       // SqlConnection sqcon = new SqlConnection(@"data source=SHUKRI\SQLEXPRESS;initial catalog = bankes;integrated security=true");
        public Form1()
        {
            InitializeComponent();
           

            
        }

        

    



        private void Form1_Load(object sender, EventArgs e)
        {
            
          

           
        }


        SqlConnection sqcon = new SqlConnection(@"data source=SHUKRI\SQLEXPRESS;initial catalog = bankes;integrated security=true");




        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtaccountname.Text == "" || txtdeposit.Text == "")
                {
                    MessageBox.Show("Please fill all required fields");
                    return;
                }

                if (!decimal.TryParse(txtdeposit.Text, out decimal Deposit) || Deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than zero");
                    return;
                }

                sqcon.Open();
                string quary;

                if (txtdatacretaed.Text == "")
                {
                    quary = "insert into accounts(FULLNAME,DEPOSIT,DATEOFCREATEACCOUNT )values(@FULLNAME,@DEPOSIT,GETDATE())"; }
                else {


                    quary = "insert into accounts (FULLNAME,DEPOSIT,DATEOFCREATEACCOUNT )values(@FULLNAME,@DEPOSIT,@DATEOFCREATEACCOUNT)";
                }
                    SqlCommand cmd = new SqlCommand(quary, sqcon);
                    cmd.Parameters.AddWithValue("@FULLNAME", txtaccountname.Text);
                    cmd.Parameters.AddWithValue("@DEPOSIT", txtdeposit.Text);
                    DateTime accountDate;


                    //  cmd.Parameters.AddWithValue("@DATEOFCREATEACCOUNT", DateTime.Now);

                    if (txtdatacretaed.Text!="")
                    {

                        cmd.Parameters.AddWithValue("@DATEOFCREATEACCOUNT", txtdatacretaed.Text);
                    }
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("secesussfull");
                    sqcon.Close();

                
            }
            catch {
                MessageBox.Show("no successfull");
            }

     


        }


        private void btnupdate_Click(object sender, EventArgs e)
        {


            {
                try
                {
                    string fullname=txtaccountname.Text;
                    if (fullname == "")
                    {
                        MessageBox.Show("pleas enter account nme");
                    }
                    sqcon.Open();

                    string sql = @"UPDATE accounts SET
        FULLNAME=@FULLNAME,
        DEPOSIT=@DEPOSIT,
        DATEOFCREATEACCOUNT=@DATEOFCREATEACCOUNT
        WHERE Accountid=@Accountid";

                    SqlCommand cmd = new SqlCommand(sql, sqcon);

                    cmd.Parameters.AddWithValue("@FULLNAME", txtaccountname.Text);
                    cmd.Parameters.AddWithValue("@DEPOSIT", decimal.Parse(txtdeposit.Text));
                    cmd.Parameters.AddWithValue("@DATEOFCREATEACCOUNT",txtdatacretaed.Text );
                    cmd.Parameters.AddWithValue("@Accountid", txtaccounid.Text);

                    int result = cmd.ExecuteNonQuery();

                    sqcon.Close();

                    if (result > 0)
                        MessageBox.Show("Successfully Updated");
                    else
                        MessageBox.Show("No Record Found");

                  
                }
                catch (Exception ex)
                {
                    sqcon.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
          txtaccounid.Clear();
            txtdeposit.Clear();
            txtaccountname.Clear();
           txtdatacretaed.Clear();  
        }

        private void btndeled_Click(object sender, EventArgs e)
        {

            try
            {
                sqcon.Open();

                string sql = "DELETE FROM Accounts WHERE AccountID=@AccountID";

                SqlCommand cmd = new SqlCommand(sql, sqcon);

                cmd.Parameters.AddWithValue("@Accountid", txtaccounid.Text);

                int result = cmd.ExecuteNonQuery();

                sqcon.Close();

                if (result > 0) {
                    MessageBox.Show("Deleted Successfully");
                }
                else { 
                    MessageBox.Show("No Record Found");


                }
                sqcon.Close();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);
            }
        }

        private void btnread_Click(object sender, EventArgs e)
        {
            sqcon.Open();
            string quary = "select*from accounts";
            SqlCommand cmd=new SqlCommand(quary, sqcon);
           SqlDataReader reader = cmd.ExecuteReader();
           DataTable dt = new DataTable();  
            dt.Load(reader);
            dataGridView1.DataSource = dt;
            reader.Close();
            sqcon.Close();
        



        }

        private void button5_Click(object sender, EventArgs e)
        {
            sqcon.Open();
            string quary = "  select count(*)from accounts";
           SqlCommand cmd= new SqlCommand(quary, sqcon);
            int count;
            count=(int)cmd.ExecuteScalar();
            lbltotal.Text = count.ToString();
            sqcon.Close();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
    }

