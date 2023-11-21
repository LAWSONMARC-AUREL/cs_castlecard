using CastleModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCastleModel
{
    [TestClass]
    public class UnitTestSpecializedPiles
    {

        [TestMethod]
        public void testCanPushBh()
        {
            BaseHeap baseHeap = new BaseHeap();
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            Card card3 = new Card(4, Card.Suit.CLUB, true);
            baseHeap.push(card1);
            Assert.IsTrue(baseHeap.canPush(card2));
            Assert.IsFalse(baseHeap.canPush(card3));
        }
        [TestMethod]
        public void testCanPushH()
        {
            Heap h = new Heap();
            Card card1 = new Card(1, Card.Suit.CLUB, true);
            Card card2 = new Card(2, Card.Suit.CLUB, true);
            h.push(card1);
            Assert.IsTrue(h.canPush(card2));

        }
        [TestMethod]
        public  void testCanPushC()
        {
            Column C = new Column();
            Card card1 = new Card(3, Card.Suit.CLUB, true);
            Card card2 = new Card(4, Card.Suit.CLUB, true);
            Card card3 = new Card(1, Card.Suit.CLUB, true);
            C.push(card2);
            Assert.IsTrue(C.canPush(card1));
            Assert.IsFalse(C.canPush(card3));
        }


    }
}
