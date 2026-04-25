using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanMemberClass_6539
{
    internal class PlaneTicket
    {
        // Field
        private string _origin;
        private string _destination;
        private int _cost;
        private string _currency;

        // Properties
        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        public string Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }
        public int Cost
        {
            get { return _cost; }
            set { _cost = value; }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }
    }
}