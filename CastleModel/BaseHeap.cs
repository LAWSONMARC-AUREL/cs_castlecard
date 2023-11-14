using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public class BaseHeap : Pile
    {
        public override bool canPush(Card card)
        {
            return Last.canCover(card);
        }

        public override bool canPop()
        {
            return false;
        }

        public BaseHeap(int number = 0)
        {
            Number = number;
            Name = "B";
        }
    }
}
