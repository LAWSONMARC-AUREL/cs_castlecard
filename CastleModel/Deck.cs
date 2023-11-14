using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public  class Deck : Pile
    {
        public override bool canPush(Card card)
        {
            return false;
        }
        public Deck(int number = 0)
        {
            Number = number;
            Name = "D";
        }

    }
}
