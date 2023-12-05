using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public class Column : Pile
    {
        public Card? First
        {
            get
            {
                return Empty ? null : this.cards[0] ;
            }
        }
            
        public override bool canPush(Card card)
        {
            return card.canCover(Last);
        }

        public Column(int number = 0)
        {
            Name = "C";
            Number= number;
        }
    }
}
