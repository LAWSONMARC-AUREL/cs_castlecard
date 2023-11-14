using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public  class Heap : Pile
    {
        public override bool canPush(Card card)
        {
            return true;
        }
        public Heap(int number = 0)
        {
            Name = "H";
            Number = number;
        }
        
    }
}
