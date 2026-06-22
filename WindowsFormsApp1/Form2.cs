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

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-UIOSLEA;Initial Catalog=Restaurant_DB;Integrated Security=True");
        private SqlDataAdapter adapt;

        private void clearData()
        {
            textBox1.Text = " ";
            textBox2.Text = " ";
            textBox3.Text = " ";
            textBox4.Text = " ";
        }

        private void DisplayData()
        {
            conn.Open();
            DataTable dt = new DataTable();
            adapt = new SqlDataAdapter("SELECT * FROM restaurant_schema.CUSTOMERS ", conn);
            adapt.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }
        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard back = new Dashboard();
            back.Show();
            this.Hide();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM restaurant_schema.Employee WHERE (ID = '" + textBox11.Text + "')", conn);
                SqlDataReader reader;
                reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    textBox1.Text = reader.GetValue(0).ToString();
                    textBox2.Text = reader.GetValue(1).ToString();
                }
                conn.Close();
                DisplayData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in searching" + ex);
            }
            finally
            {
                conn.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox8.Text != "" && textBox6.Text != "" && textBox1.Text != "")
            {
                SqlCommand cmd = new SqlCommand("UPDATE restaurant_schema.FIRST_NAME = '" + textBox2.Text + "' ,LAST_NAME = '" + textBox3.Text+"', Email = '"+ textBox4.Text+ "',PHONE= '"+ textBox5.Text+ "',SEX = '" + textBox7.Text + "', BIRTH_DATE ='"+ textBox9.Text + "',SALARY= '"+ textBox10.Text + "',DEPARTMENT_ID='"+ textBox6.Text + "',Manger id ='"+textBox8.Text + "' WHERE ID = '" + textBox1.Text + "' ", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Recorde Updates Successfully");
                DisplayData();
                clearData();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                SqlCommand cmd = new SqlCommand("DELETE restaurant_schema.employeee WHERE ID = '" + textBox1.Text + "' ", conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
                MessageBox.Show("Recorde Deleted Successfully");
                DisplayData();
                clearData();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("insert into restaurant_schema.FIRST_NAME = '" + textBox2.Text + "' ,LAST_NAME = '" + textBox3.Text + "', Email = '" + textBox4.Text + "',PHONE= '" + textBox5.Text + "',SEX = '" + textBox7.Text + "', BIRTH_DATE ='" + textBox9.Text + "',SALARY= '" + textBox10.Text + "',DEPARTMENT_ID='" + textBox6.Text + "',Manger id ='" + textBox8.Text + "', ID = '" + textBox1.Text + "' ", conn);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
            MessageBox.Show("Recorde Updates Successfully");
            DisplayData();
            clearData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DisplayData();
        }
    }
}
