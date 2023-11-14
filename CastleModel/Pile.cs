using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public abstract class Pile
    {
        public List<Card> Cards;
        public int Count { get { return Cards.Count; } }

        public Card? Last
        {
            get
            {
                Card? card = null;
                if (Cards.Count >= 0)
                {
                    card = Cards[Cards.Count - 1];

                }
                return card;

            }
        }

        public bool Empty { get { return Cards.Count == 0; } }
        public string Name { get; set; }
        public int Number { get; set; }

        public void push(Card c)
        {
            Cards.Add(c);
        }
        public  abstract bool canPush();

        public void clear()
        {
            Cards.Clear();
        }
        public virtual bool canPop()
        {
            return !this.Empty;
        }

        public List<Card>  pop()
        {  if (this.Empty)
            {
                throw new InvalidOperationException("la pile est vide");
            }
           Cards.RemoveAt(Cards.Count - 1);
           return Cards;
        }

        public override string ToString()
        {
            return $"{Name+Number}";
        }
    }
}
