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
        public override Move.Pile MovePile
        {
            get
            {
                Move.Pile pile = new Move.Pile();
                pile.Name = Move.PileName.HEAP;
                pile.Number = this.Number;
                return pile;
            }
        }

        public override void ApplyMove(Castle castle, Move move)
        {
            Pile? p = null;
            if (move.To == null)
            {
                p = castle.SearchPileForCard(CardToMove);
                if (p == null)
                {
                    throw new ArgumentException("aucune pile de destination trouvée");
                }
                move.To = p.MovePile;
            }
            else
            {
                p = castle.GetPile(move.To);
            }
            /*
            if (move.To.Name == Move.PileName.BASEHEAP) 
            {
                int? n = castle.GetBaseHeapFor(Last);
                if (n == null)
                {
                    throw new ArgumentException($"Aucun déplacement possible depuis le tas de distribution {Name} vers une pile base");
                }
                move.To.Number = n;
                Pile c = castle.GetPile(move.To);
                c.Push(this.pop());
            }
               
            else if (move.To.Name == Move.PileName.COLUMN)
            {
                int? n = castle.GetColumnFor(Last,true);
                if (n == null)
                {
                    throw new ArgumentException($"Aucun déplacement possible depuis le tas de distribution {Name} vers une pile colonne");

                }
                move.To.Number = n;
                Pile c = castle.GetPile(move.To);
                c.Push(this.pop());
            }
            
            }
            */
            p.Push(this.pop());
        }

        public  override Card? CardToMove
        {
            get
            {
                if (!Empty)
                {
                    return Last;
                }
                return null;
            }
        }
    }
}
