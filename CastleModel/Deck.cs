using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public  class Deck : Pile
    {   
        
        private Heap[] heaps;
        public override Move.Pile MovePile { get
            {
                Move.Pile pile = new Move.Pile();
                pile.Name = Move.PileName.DECK;
                return pile;
            } }
        public override bool canPush(Card card)
        {
            return false;
        }
        public Deck(params Heap[] heaps)
        {
            Number = 1;
            Name = "D";
            this.heaps = new Heap[heaps.Length];
            for (int i = 0; i < heaps.Length; i++)
            {
                this.heaps[i] = heaps[i];
            }
        }

        public bool CanDistribute()
        {
            return this.heaps.Length != 0 && this.heaps.Length >=3;
        }
        public void Distribute()
        {
            
            if (CanDistribute())
            {
                for(int i = 0; i < this.heaps.Length; i++)
                {
                    heaps[i].Push(pop());
                }
            }

        }

        public override void ApplyMove(Castle castle, Move move)
        {
            Distribute();
        }

    }
}
