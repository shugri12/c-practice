using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sql_AND_C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      static string connect = @"data source=SHUKRI\SQLEXPRESS;initial catalog=univ;Integrated Security=True";
        SqlConnection conn = new SqlConnection(connect);
        private void btnread_Click(object sender, EventArgs e)
        {
            // read
            using (SqlConnection conn = new SqlConnection(connect))
            {

                SqlDataAdapter dat = new SqlDataAdapter("select* from student",conn);
                DataTable dt=new DataTable();
                dat.Fill(dt);
                dataGridView1.DataSource = dt;

               





            }
        }

        private void btninsert_Click(object sender, EventArgs e)
        {

            // craate quary insrt
            string sql = "insert into student values(@stID,@FUllname,@age,@mobile)";
            conn.Open();
            SqlCommand cmd=new SqlCommand(sql,conn);
            cmd.Parameters.AddWithValue("@stID", txtid.Text);
            cmd.Parameters.AddWithValue("@FUllname", txtfullnaame.Text);
            cmd.Parameters.AddWithValue("@age", txtage.Text);
            cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
            cmd.ExecuteNonQuery();
            MessageBox.Show("secussuful ");
            conn.Close();
        











                //String sql = "insert into student values(@stID,@FUllname,@age,@mobile)";
                //conn.Open();
                //// sql command
                //SqlCommand cmd = new SqlCommand(sql, conn);
                //cmd.Parameters.AddWithValue("@stID", txtid.Text);
                //cmd.Parameters.AddWithValue("@FUllname", txtfullnaame.Text);
                //cmd.Parameters.AddWithValue("@age", txtage.Text);
                //cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                //cmd.ExecuteNonQuery();
                //MessageBox.Show("xogta wlaa xareye");
                //conn.Close();
            }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            conn.Open();
            string sqlquary = "update student set FUllname=@FUllname,age=@age,mobile=@mobile WHERE stID=@stID ";
            SqlCommand sqlcom=new SqlCommand(sqlquary,conn);
            sqlcom.Parameters.AddWithValue("@FUllname", txtfullnaame.Text);
            sqlcom.Parameters.AddWithValue("@age",txtage.Text);
            sqlcom.Parameters.AddWithValue("@mobile", txtmobile.Text);
            sqlcom.Parameters.AddWithValue("@stID", txtid.Text);
            int result=sqlcom.ExecuteNonQuery();
            if (result > 0)
            {
                MessageBox.Show("secuss full your update");

            }
            else
            {
                MessageBox.Show("no sucessfull");

            }
            conn.Close();



                














            //conn.Open();
            //string quary = "update student set FUllname=@FUllname,age=@age,mobile=@mobile WHERE stID=@stID";
            //SqlCommand  comd= new SqlCommand(quary, conn);
            //comd.Parameters.AddWithValue("@stID", txtid.Text);
            //comd.Parameters.AddWithValue("@FUllname", txtfullnaame.Text);
            //comd.Parameters.AddWithValue("@age", txtage.Text);
            //comd.Parameters.AddWithValue("@mobile", txtmobile.Text);


            //int resule=comd.ExecuteNonQuery();
            //if (resule >0)
            //{
            //    MessageBox.Show("sacussfull you are update");
            //}
            //else
            //{
            //    MessageBox.Show("update wax ba kaqaldan");
            //}
            //conn.Close();



        }

        private void btndalede_Click(object sender, EventArgs e)
        {
            conn.Open();
            String sqlquary = "delete from student where stID=@stID";
            
            SqlCommand comd= new SqlCommand(sqlquary, conn);
            comd.Parameters.AddWithValue("@stID",txtid.Text);
            int risult;
            risult = comd.ExecuteNonQuery();
            if (risult > 0) {
                MessageBox.Show("Delated","walatirtiray" , MessageBoxButtons.OK,MessageBoxIcon.Information );
            }
            else
            {
                MessageBox.Show("error", "waladiiday", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Close();

        }
    }
           
    }
