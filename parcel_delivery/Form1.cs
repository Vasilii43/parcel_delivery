using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parcel_delivery
{
    public partial class Form1 : Form
    {
        // создание списка
        List<Parcel> Parcels = new List<Parcel>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            if (Properties.Settings.Default.role == 0)
            {
                button1.Visible = true;
                button1.Enabled = true;
            }

            DBLOAD();// загрузка данных из бд
            PRINT();  // отображение данных из бд
        }

        void DBLOAD()
        {
            Parcels.Clear(); // Очищаем список перед новой загрузкой

            // Создаём объект подключения к SQL Server
            SqlConnection conn = new SqlConnection();
            // Используем строку подключения из настроек проекта
            conn.ConnectionString = Properties.Settings.Default.parcel_deliveryConnectionString;
            conn.Open(); // Открываем соединение

            // Создаём команду SQL-запроса
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT 
                        p.parcel_id,
                        p.tracking_number,
                        p.sender_id,
                        p.recipient_id,
                        p.send_point_id,
                        p.receive_point_id,
                        p.weight_kg,
                        p.dimensions,
                        p.parcel_type,
                        p.declared_value,
                        p.shipping_cost,
                        p.payment_status,
                        p.payment_method,
                        p.status,
                        ps.sender_name,
                        pr.first_name,
                        pp.point_name
                        FROM parcels p
                        JOIN senders ps ON p.sender_id = ps.""sender_id""
                        JOIN recipients pr ON p.recipient_id = pr.""recipient_id""
                        JOIN pickup_points pp ON p.receive_point_id = pp.""point_id""";// соединение таблиц

            SqlDataReader reader = cmd.ExecuteReader(); // выполнение запроса и читка результата

            while (reader.Read())
            {
                Parcel p = new Parcel(); // создание новой услуги

                // Присваиваем значения из БД полям объекта
                p.parcel_id = Convert.ToInt32(reader["parcel_id"]);
                p.tracking_number = reader["tracking_number"].ToString();
                p.sender_id = Convert.ToInt32(reader["sender_id"]);
                p.recipient_id = Convert.ToInt32(reader["recipient_id"]);
                p.send_point_id = Convert.ToInt32(reader["send_point_id"]);
                p.receive_point_id = Convert.ToInt32(reader["receive_point_id"]);
                p.weight_kg = Convert.ToDecimal(reader["weight_kg"]);
                p.dimensions = reader["dimensions"].ToString();
                p.parcel_type = reader["parcel_type"].ToString();
                p.declared_value = Convert.ToDecimal(reader["declared_value"]);
                p.shipping_cost = Convert.ToDecimal(reader["shipping_cost"]);
                p.payment_status = reader["payment_status"].ToString();
                p.payment_method = reader["payment_method"].ToString();
                p.status = reader["status"].ToString();
                p.sender_name = reader["sender_name"].ToString();
                p.first_name = reader["first_name"].ToString();
                p.point_name = reader["point_name"].ToString();
                Parcels.Add(p);// добавление в список
            }

            reader.Close();// Закрываем чтение данных
            conn.Close();   // Закрываем соединение

        }
        // Метод для отрисовки интерфейса
        void PRINT()
        {
            flowLayoutPanel1.Controls.Clear();// Удаляем старые панели


            foreach (Parcel p in Parcels) // Проходим по каждой посылке
            {


                Panel panel = new Panel
                {
                    Size = new Size(700, 110),// Размер панели
                    BorderStyle = BorderStyle.FixedSingle, // Обводка
                    Padding = new Padding(10),// Внутренний отступ
                    Margin = new Padding(10)// Внешний отступ

                };

                // инфа о номере заказа
                Label number = new Label
                {
                    Text = $"номер заказа: {p.tracking_number} | {p.point_name}",
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    Dock = DockStyle.Top
                };

                // инфа о заказчике
                Label recieve = new Label
                {
                    Text = $"Заказчик: {p.first_name}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top// Прикреплён к верхней части панели
                };

                // инфа о отправителе
                Label senderr = new Label
                {
                    Text = $"Отправаитель: {p.sender_name}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top
                };

                // инфа о способе оплаты
                Label payment = new Label
                {
                    Text = $"Способ оплаты: {p.payment_method}",
                    Font = new Font("Arial", 10),
                    Dock = DockStyle.Top
                };

                // инфа о статусе
                Label status = new Label
                {
                    Text = $"Статсус: {p.status}",
                    Font = new Font("Arial", 10),
                    Width = 190,
                    Location = new Point(panel.Width - 200, 10) // Смещение вправо
                };

                // Кнопка редактирования
                Button button_ed = new Button
                {
                    Text = "Р",
                    Location = new Point(panel.Width - 140, panel.Height - 40),
                    Height = 30,
                    Width = 30
                };

                // Кнопка доп информации о посылке
                Button button_info = new Button
                {
                    Text = "ИНФ.",
                    Location = new Point(panel.Width - 90, panel.Height - 40),
                    Height = 30,
                    Width = 70
                };

                // Обработчик события нажатия на кнопку редактирования
                button_ed.Click += (sender, e) => EditAPP(p);

                // Обработчик события нажатия на кнопку информации
                button_info.Click += (sender, e) => Info(p);

                // разделение ролей и добавление элементов на панель
                if (Properties.Settings.Default.role == 0)
                {
                    panel.Controls.Add(button_info);
                    panel.Controls.Add(button_ed);
                    panel.Controls.Add(status);
                    panel.Controls.Add(payment);
                    panel.Controls.Add(senderr);
                    panel.Controls.Add(recieve);
                    panel.Controls.Add(number);
                }

                else
                {
                    panel.Controls.Add(status);
                    panel.Controls.Add(payment);
                    panel.Controls.Add(senderr);
                    panel.Controls.Add(recieve);
                    panel.Controls.Add(number);
                }

                // Добавляем панель на форму
                flowLayoutPanel1.Controls.Add(panel);

            }
        }

        private void Info(Parcel p)
        {
            FormInfo f = new FormInfo();

            // Фильтруем BindingSource, чтобы показать нужную информацию о посылке на форме доп инфы
            f.parcelsBindingSource.Filter = $"parcel_id = {p.parcel_id}";

            f.ShowDialog();


        }

        private void EditAPP(Parcel p)
        {
            FormaADD f = new FormaADD();


            f.parcelsBindingSource.Filter = $"parcel_id = {p.parcel_id}";

            f.ShowDialog();


            DBLOAD();
            PRINT();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ADDFORM f = new ADDFORM(); // Открываем форму добавления
            if (f.ShowDialog() == DialogResult.OK) // Если пользователь нажал "ОК"
            {
                SqlConnection conn = new SqlConnection();
                conn.ConnectionString = Properties.Settings.Default.parcel_deliveryConnectionString;
                conn.Open();

                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO parcels 
                    (parcel_id, tracking_number, sender_id, recipient_id, send_point_id, receive_point_id, weight_kg, dimensions, parcel_type, declared_value, shipping_cost, payment_status, payment_method, status)
                    VALUES 
                    (@parcel_id, @tracking_number, @sender_id, @recipient_id, @send_point_id, @receive_point_id, @weight_kg, @dimensions, @parcel_type, @declared_value, @shipping_cost, @payment_status, @payment_method, @status)";


                cmd.Parameters.Add("@parcel_id", SqlDbType.Int).Value = Convert.ToInt32(f.textBox2.Text);
                cmd.Parameters.Add("@tracking_number", SqlDbType.NVarChar).Value = f.textBox3.Text;
                cmd.Parameters.Add("@sender_id", SqlDbType.Int).Value = f.textBox4.Text;
                cmd.Parameters.Add("@recipient_id", SqlDbType.Int).Value = Convert.ToInt32(f.textBox1.Text);
                cmd.Parameters.Add("@send_point_id", SqlDbType.Int).Value = Convert.ToDecimal(f.textBox5.Text);
                cmd.Parameters.Add("@receive_point_id", SqlDbType.Int).Value = Convert.ToInt32(f.textBox6.Text);
                cmd.Parameters.Add("@weight_kg", SqlDbType.Decimal).Value = Convert.ToDecimal(f.textBox14.Text);
                cmd.Parameters.Add("@dimensions", SqlDbType.NVarChar).Value = f.textBox8.Text;
                cmd.Parameters.Add("@parcel_type", SqlDbType.VarChar).Value = f.textBox7.Text;
                cmd.Parameters.Add("@declared_value", SqlDbType.Decimal).Value = Convert.ToDecimal(f.textBox12.Text);
                cmd.Parameters.Add("@shipping_cost", SqlDbType.Decimal).Value = Convert.ToDecimal(f.textBox9.Text);
                cmd.Parameters.Add("@payment_status", SqlDbType.VarChar).Value = f.textBox11.Text;
                cmd.Parameters.Add("@payment_method", SqlDbType.VarChar).Value = f.textBox10.Text;
                cmd.Parameters.Add("@status", SqlDbType.VarChar).Value = f.textBox13.Text;
                cmd.ExecuteNonQuery();


                DBLOAD();
                PRINT();
            }
        }
    }
}
