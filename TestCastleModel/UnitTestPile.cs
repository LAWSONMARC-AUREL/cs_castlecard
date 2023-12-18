using CastleModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCastleModel
{
    [TestClass]
    public class TestPile : Pile
    {
        public  override bool canPush(Card card)
        {
            return true;
        }
        public override Move.Pile MovePile
        {
            get
            {
                Move.Pile pile = new Move.Pile();
                switch (this.Name)
                {
                    case "C":
                        pile.Name = Move.PileName.COLUMN;
                        break;
                    case "H":
                        pile.Name = Move.PileName.HEAP;
                        break;
                    case "B":
                        pile.Name = Move.PileName.BASEHEAP;
                        break;
                    case "D":
                        pile.Name= Move.PileName.DECK;
                        return pile;
                }
                pile.Number= this.Number; 
                return pile;
            }
        }

        [TestMethod]
        public void TestEmptyAndPush()
        {   //cas ou la pile est vide 
            TestPile pile= new TestPile();
            Assert.IsTrue(pile.Empty);
            //cas ou la pile n'est pas vide donc push marche 
            Card card = new Card(10,Card.Suit.CLUB,true);
            Card card1 = new Card(1,Card.Suit.CLUB,true);
            Card card2 = new Card(2,Card.Suit.CLUB,true);
            pile.Push(card);
            pile.Push(card2);
            pile.Push(card1);
            Assert.AreEqual(3,pile.Count);
     
        }

        public void TestClear()
        {
            TestPile pile = new TestPile();
             
            Card card = new Card(10, Card.Suit.CLUB, true);
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            pile.Push(card);
            pile.Push(card2);
            pile.Push(card1);
            pile.clear();
            Assert.IsTrue(pile.Empty);
        }
        [TestMethod]
        public void TestLast()
        {
            TestPile pile = new TestPile();
            Card card = new Card(10, Card.Suit.CLUB, true);
            pile.Push(card);
            Assert.AreEqual(card, pile.Last);
        }

        public void TestPop()
        {
            TestPile pile = new TestPile();

            Card card = new Card(10, Card.Suit.CLUB, true);
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            pile.Push(card);
            pile.Push(card2);
            pile.Push(card1);
            pile.pop();
            Assert.AreEqual(2,pile.Count);
            Assert.AreEqual(pile.Last, card1);
;            
        }

       

        
       




        

       
    }
}
