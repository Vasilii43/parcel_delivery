using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace parcel_delivery
{
    public partial class FormaADD : Form
    {
        public FormaADD()
        {
            InitializeComponent();
        }

        private void FormaADD_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet.pickup_points". При необходимости она может быть перемещена или удалена.
            this.pickup_pointsTableAdapter.Fill(this.parcel_deliveryDataSet.pickup_points);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet.recipients". При необходимости она может быть перемещена или удалена.
            this.recipientsTableAdapter.Fill(this.parcel_deliveryDataSet.recipients);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet.senders". При необходимости она может быть перемещена или удалена.
            this.sendersTableAdapter.Fill(this.parcel_deliveryDataSet.senders);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet.parcels". При необходимости она может быть перемещена или удалена.
            this.parcelsTableAdapter.Fill(this.parcel_deliveryDataSet.parcels);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet1.senders". При необходимости она может быть перемещена или удалена.
            this.sendersTableAdapter.Fill(this.parcel_deliveryDataSet.senders);
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Validate();// Проверка правильности заполнения всех элементов ввода
            parcelsBindingSource.EndEdit();// Завершение редактирования текущей записи
            parcelsTableAdapter.Update(parcel_deliveryDataSet);// Обновление базы данных на основе внесённых изменений
        }
    }
}
