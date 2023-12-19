using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public class Castle
    {
        private Deck deck;
        private Column[] columns;
        private Heap[] heaps;
        private BaseHeap[] baseHeaps;

        public BaseHeap[] BaseHeaps { get { return baseHeaps; }  }
        public Column[] Columns { get { return columns; }}
        public Heap[] Heaps { get { return heaps; }}
        public Deck Deck { get { return deck; }}
        public bool Finished { get
            {
                foreach(BaseHeap bh in baseHeaps)
                {
                    if (bh.Count < 13)
                    {
                        return false;
                    }

                }
                return true;
            } }


        public Castle()
        {
            heaps = new Heap[3];
            heaps[0] = new Heap(1);
            heaps[1] = new Heap(2);
            heaps[2] = new Heap(3);
            columns=new Column[6];
            for(int i = 0; i < columns.Length; i++)
            {
                columns[i]=new Column(i+1);
            }
            baseHeaps = new BaseHeap[4];
            for(int i = 0; i < baseHeaps.Length; i++)
            {
                baseHeaps[i]=new BaseHeap(i+1);

            }
            deck = new Deck(heaps);
            
        }

        public void Distribute()
        {
            foreach(Heap heap in Heaps)
            {
                heap.clear();
            }
            foreach(BaseHeap baseHeap in BaseHeaps)
            {
                baseHeap.clear();
            }
            Deck.clear();
            foreach(Column column in Columns)
            {
                column.clear();
            }

            baseHeaps[0].Push(new Card(1, Card.Suit.CLUB, true));
            baseHeaps[1].Push(new Card(1, Card.Suit.DIAMOND, true));
            baseHeaps[2].Push(new Card(1, Card.Suit.HEART, true));
            baseHeaps[3].Push(new Card(1, Card.Suit.SPADE, true));

            Random random = new Random();
            List<Card> cards = new List<Card>();
            for(int i = 2;i<14;i++)
            {
                cards.Add(new Card(i, Card.Suit.CLUB,true));
                cards.Add(new Card(i, Card.Suit.DIAMOND,true));
                cards.Add(new Card(i,Card.Suit.HEART,true));
                cards.Add(new Card(i,Card.Suit.SPADE,true));
                
            }

            for(int i = 0; i < columns.Length; i++)
            {
                int index = random.Next(cards.Count);
                columns[i].Push(cards[index]);
                cards.RemoveAt(index);

            }
            while (cards.Count != 0)
            {
                int index=random.Next(cards.Count);
                cards[index].Visible = false;
                deck.Push(cards[index]);
                cards.RemoveAt(index);
            }
        }

        public Pile GetPile(Move.Pile pile)
        {
            CastleModel.Pile[] _pile = null;
            switch (pile.Name)
            {
                case Move.PileName.COLUMN :
                    _pile = Columns;
                    break;
                case Move.PileName.HEAP:
                    _pile= Heaps;
                    break;
                case Move.PileName.BASEHEAP :
                    _pile= BaseHeaps;
                    break;
                case Move.PileName.DECK:
                    return Deck;
            }
            if (pile.Number < 0 || pile.Number > _pile.Length)
            {
                throw new ArgumentException($"Le numéro de pile {pile.Number} n'existe pas pour {pile.Name.ToString()} ");

            }
            return _pile[pile.Number.Value - 1];
        }

        public int? GetColumnFor(Card? card, bool b)
        {
            int? n = null;
            foreach(Column col in Columns)
            {
                if (b)
                {
                    if (col.Empty)
                    {
                         n= col.Number;
                    }
                    else if (col.canPush(card))
                    {
                        return col.Number;
                    }
                }
                else
                {
                    if(!(col.Empty) && col.canPush(card))
                    {
                        return col.Number;
                    }
                }
                
            }
            return n;
        }

        public int? GetBaseHeapFor(Card card)
        {
            int? res = null;
            foreach (BaseHeap b in baseHeaps)
            {
                if (b.canPush(card))
                {
                    res = b.Number;
                }
            }
            return res;
        }
        public void ApplyMove(Move move)
        {
           
            Pile pile_source = this.GetPile(move.From);
            pile_source.ApplyMove(this, move);
            
            
            
        }

        public void ApplyMove(string move)
        {
            Move move1 = new Move(move);
            ApplyMove(move1);
        }

        public Move? SearchMoveToBaseHeap()
        {   Move? move = null;
            foreach (BaseHeap b in baseHeaps)
            {
                foreach(Column c in Columns)
                {
                    if (!c.Empty && b.canPush(c.Last))
                    {
                        move = new Move(c, b);
                        return move;
                    }
                }

                foreach (Heap h in Heaps)
                {
                    if (!h.Empty && b.canPush(h.Last))
                    {
                         move = new Move(h, b);
                        return move;
                    }
                }

            }
            return move;
        }

        public Pile? SearchPileForCard(Card? card)
        {   
            if (card == null)
            {
                throw new ArgumentException("Aucune carte à déplacer");
            }
            else
            {
                foreach(BaseHeap b in baseHeaps)
                {
                    if (b.canPush(card)) { return b; }
                }

                foreach(Column col in Columns)
                { 
                    if (!col.Empty && col.canPush(card)) 
                    { 
                        return col; 
                    } 
                }

                foreach(Column col in Columns) { if (col.Empty) { return col; } }
            }
            return null;
        }
    }   



}
