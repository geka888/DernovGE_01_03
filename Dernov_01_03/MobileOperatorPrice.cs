using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dernov_01_03
{
    class MobileOperatorPrice : MobileOperator
    {
        public bool P { get; set; }

        public MobileOperatorPrice(string name_operator, double price_minuta, double area,bool p)
            : base(name_operator,price_minuta,area)
        {
            P = p;
        }

        public override double Quality()
        {
            double baseQuality = base.Quality();
            return P ? 0.5 * baseQuality : 2.5 * baseQuality;
        }
        public override string GetInfo()
        {
            return base.GetInfo() + $"\nКачество с платой: {Quality():F2}";
          
        }
    }
}
