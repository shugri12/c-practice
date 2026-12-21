using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace sql_coomnd_object
{

    public partial class Form1 : Form
    {
        string conuction = " Data Source= SHUKRI\\SQLEXPRESS;initial Catalog =sqlCommand ; Integrated Security=True";
        void save(Action<DataTable> charge)
        {


            SqlConnection con = new SqlConnection(conuction);
            SqlDataAdapter da = new SqlDataAdapter("select*from student", conn);
            SqlCommandBuilder sb = new SqlCommandBuilder(da);
            DataTable dt = new DataTable();
            da.Fill(dt);
            charge(dt);
            da.Update(dt);
            dt.Clear();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }


        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {



        }
        SqlConnection conn = new SqlConnection(" Data Source= SHUKRI\\SQLEXPRESS;initial Catalog =sqlCommand ; Integrated Security=True ");

        private void btnload_Click(object sender, EventArgs e)
        {
            // SqlConnection conn=new SqlConnection(" Data Source= SHUKRI\\SQLEXPRESS;initial Catalog =sqlCommand ; Integrated Security=True ");
            SqlDataAdapter da = new SqlDataAdapter("select*from student", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }


        private void btnsave_Click(object sender, EventArgs e)
        {
            save(dt => dt.Rows.Add( int.Parse(txtphone.Text),txitstudentname.Text, int.Parse(txtstudentid.Text)));






        }

        private void btndaled_Click(object sender, EventArgs e)
        {
            save(dt =>
            {
                DataRow[] rows = dt.Select("studentID=" + int.Parse(txtstudentid.Text));
                foreach (DataRow row in rows)
                    row.Delete();
                MessageBox.Show(rows.Length + " qeyb aya latirtiray");

            });
        }

        private void btnupdtae_Click(object sender, EventArgs e)
        {
            save(dt =>
            {
                DataRow[] rows = dt.Select("studentNAME = '" + txitstudentname.Text + "'");
                foreach (DataRow row in rows)
                {
                    row["studentID"] = txtstudentid.Text;
                    row["phone"] = txtphone.Text;

                }
                MessageBox.Show(rows.Length + "qeyb aya labdalay");
            });

        }
    }
}
