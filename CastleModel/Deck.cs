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
        public override bool canPush(Card card)
        {
            return false;
        }
        public Deck(Heap[] heaps,int number = 1)
        {
            Number = number;
            Name = "D";
            this.heaps = new Heap[heaps.Length];
            for (int i = 0; i < heaps.Length; i++)
            {
                this.heaps[i] = heaps[i];
            }
        }

        public bool CanDistribute()
        {
            if(!this.Empty)
        }

    }
}
