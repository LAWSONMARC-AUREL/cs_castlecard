using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public abstract class Pile
    {
        protected List<Card> cards= new List<Card>();
        public int Count { get { return cards.Count; } }

        public Card? Last
        {
            get
            {
                Card? card = null;
                if (cards.Count >= 0)
                {
                    card = cards[cards.Count - 1];

                }
                return card;

            }
        }
        public abstract Move.Pile MovePile { get; }

        public bool Empty { get { return cards.Count == 0; } }
        public string Name { get; set; }
        public int Number { get; set; }

        public void Push(Card c)
        {
            cards.Add(c);
        }
        public  abstract bool canPush(Card card);

        public void clear()
        {
            cards.Clear();
        }
        public virtual bool canPop()
        {
            return !this.Empty;
        }

        public Card  pop()
        {  if (this.Empty)
            {
                throw new InvalidOperationException("la pile est vide");
            }
            Card card = Last;
            card.Visible = true;
           cards.RemoveAt(cards.Count - 1);
           return card;
        }

        public override string ToString()
        {
            return $"{Name+Number}";
        }

        public IEnumerator<Card> GetEnumerator()
        {
            return cards.GetEnumerator();
        }

        public virtual void ApplyMove(Castle castle, Move move)
        {
            throw new ArgumentException($"Un déplacement depuis la pile {this.Name}");
        }

        public virtual Card? CardToMove { get; }
    }
}
