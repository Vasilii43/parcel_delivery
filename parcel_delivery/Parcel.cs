using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace parcel_delivery
{
    internal class Parcel
    {
        public int parcel_id;
        public string tracking_number;
        public int sender_id;
        public int recipient_id;
        public int send_point_id;
        public int receive_point_id;
        public decimal weight_kg;
        public string dimensions;
        public string parcel_type;
        public decimal declared_value;
        public decimal shipping_cost;
        public string payment_status;
        public string payment_method;
        public string status;
        public string sender_name;
        public string point_name;
        public string first_name;
    }
}
