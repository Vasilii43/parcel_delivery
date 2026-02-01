using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace parcel_delivery
{
    public partial class Formautorization : Form
    {
        List<Autorization> autorizations = new List<Autorization>();
        public Formautorization()
        {
            InitializeComponent();
        }

        private void Formautorization_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            Autorization lp = new Autorization();
            SqlConnection conn = new SqlConnection(Properties.Settings.Default.parcel_deliveryConnectionString);
            conn.Open();
            SqlCommand comm = conn.CreateCommand();
            comm.CommandText = "SELECT * FROM autorization";
            SqlDataReader reader = comm.ExecuteReader();
            while (true)//вечный цикл 
            {
                if (reader.Read())//проверка на чтение reader-а 
                {
                    lp.login = reader["login"].ToString();
                    lp.password = reader["password"].ToString();
                    Properties.Settings.Default.role = Convert.ToInt32(reader["role"]);
                    if (textBox1.Text == lp.login && textBox2.Text == lp.password)
                    {

                        f.ShowDialog();
                        break;//вылет с цикла при правильном вводе данных
                    }
                }
                else
                {       // уведомление о неправильном вводе данных
                    MessageBox.Show("Неверный логин или пароль", "Ошибка входа", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    break;// вылет с цикла при неправильном вводе данных
                }
            }

            reader.Close();// хакрыли reader
            conn.Close(); // закрыли подключение
        }

        private void label3_Click(object sender, EventArgs e)
        {
            FormADDUSERcs f = new FormADDUSERcs();
            f.ShowDialog();
        }
    }
}
