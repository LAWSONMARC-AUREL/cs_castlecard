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

        [TestMethod]
        public void TestEmptyAndPush()
        {   //cas ou la pile est vide 
            TestPile pile= new TestPile();
            Assert.IsTrue(pile.Empty);
            //cas ou la pile n'est pas vide donc push marche 
            Card card = new Card(10,Card.Suit.CLUB,true);
            Card card1 = new Card(1,Card.Suit.CLUB,true);
            Card card2 = new Card(2,Card.Suit.CLUB,true);
            pile.push(card);
            pile.push(card2);
            pile.push(card1);
            Assert.AreEqual(3,pile.Count);
     
        }

        public void TestClear()
        {
            TestPile pile = new TestPile();
             
            Card card = new Card(10, Card.Suit.CLUB, true);
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            pile.push(card);
            pile.push(card2);
            pile.push(card1);
            pile.clear();
            Assert.IsTrue(pile.Empty);
        }
        [TestMethod]
        public void TestLast()
        {
            TestPile pile = new TestPile();
            Card card = new Card(10, Card.Suit.CLUB, true);
            pile.push(card);
            Assert.AreEqual(card, pile.Last);
        }

        public void TestPop()
        {
            TestPile pile = new TestPile();

            Card card = new Card(10, Card.Suit.CLUB, true);
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            pile.push(card);
            pile.push(card2);
            pile.push(card1);
            pile.pop();
            Assert.AreEqual(2,pile.Count);
            Assert.AreEqual(pile.Last, card1);
;            
        }

       

        
       




        

       
    }
}
