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

        public override Move.Pile MovePile
        {
            get
            {
                Move.Pile pile = new Move.Pile();
                pile.Name = Move.PileName.COLUMN;
                pile.Number= this.Number; 
                return pile;
            }
        }
        public override void ApplyMove(Castle castle, Move move)
        {
            Pile? c = null;
            if (move.To == null)
            {   
                c = castle.SearchPileForCard(Last);
                if (c != null)
                {
                    if (c.Empty)
                    {
                        c = null;
                    }
                }
                if(c == null)
                {
                    c = castle.SearchPileForCard(First);
                    if (c == null)
                    {
                        throw new ArgumentException("aucune pile de destination trouvée ");
                    }
                }
                move.To = c.MovePile;
            }
            else
            {
                c = castle.GetPile(move.To);
            }
            if (move.To.Name == Move.PileName.BASEHEAP)
            {
                /*
                int? n = castle.GetBaseHeapFor(Last);
                if(n== null)
                {
                    throw new ArgumentException($"Aucun déplacement possible depuis le tas de distribution {Name} vers une pile base");
                }
                move.To.Number = n;
                Pile c = castle.GetPile(move.To);
                */
                while (!Empty)
                {
                    c.Push(this.pop());
                }
            }
            else if(move.To.Name == Move.PileName.COLUMN)
            {
                /*
                int? n = castle.GetColumnFor(First,false);
                if (n == null)
                {
                    throw new ArgumentException($"Aucun déplacement possible depuis le tas de distribution {Name} vers une colonne");
                }
                move.To.Number = n;
                Pile c = castle.GetPile(move.To);
                */
                for (int i = 0; i < cards.Count();i++)
                {
                    c.Push(this.cards[i]);
                }
                this.clear();
             

            }
        }

        public override Card? CardToMove
        {
            get
            {
                if (!Empty)
                {
                    return First;
                }
                return null;
            }
        }
    }
}
