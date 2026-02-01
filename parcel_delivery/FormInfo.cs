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
    public partial class FormInfo : Form
    {
        public FormInfo()
        {
            InitializeComponent();
        }

        private void FormInfo_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "parcel_deliveryDataSet1.parcels". При необходимости она может быть перемещена или удалена.
            this.parcelsTableAdapter.Fill(this.parcel_deliveryDataSet1.parcels);

        }
    }
}
