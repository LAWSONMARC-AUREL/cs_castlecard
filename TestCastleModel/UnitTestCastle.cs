using CastleModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestCastleModel
{
    [TestClass]
    public class UnitTestCastle
    {
        [TestMethod]
        public void TestGetPile()
        {
            Castle castle = new Castle();
            Move.Pile pile = new Move.Pile();
            pile.Name = Move.PileName.COLUMN;
            pile.Number = 2;
            Assert.AreEqual(castle.Columns[1],castle.GetPile(pile));

            
            pile.Name = Move.PileName.HEAP;
            pile.Number = 2;
            Assert.AreEqual(castle.Heaps[1],castle.GetPile(pile));

            
            pile.Name = Move.PileName.BASEHEAP;
            pile.Number = 2;
            Assert.AreEqual(castle.BaseHeaps[1],castle.GetPile(pile));

            pile.Name= Move.PileName.HEAP;
            pile.Number = 3;
            Assert.ThrowsException<ArgumentException>(() =>
            castle.GetPile(pile));
        }

    }
}
