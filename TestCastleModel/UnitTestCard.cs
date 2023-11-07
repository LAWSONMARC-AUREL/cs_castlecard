using CastleModel;
using static CastleModel.Card;

namespace TestCastleModel
{
    [TestClass]
    public class UnitTestCard
    {
        [TestMethod]
        public void TestFaceConstructor()
        {

           for(int i = 1; i <= Face.acceptedValues.Count(); i++)
            {
                Face f= new Face(i);
                Assert.AreEqual(i, f.Value);
            }

           for (int i = 0; i < Face.acceptedValues.Count(); i++)
           { 
                Face f = new Face(Face.acceptedValues[i]);
                Assert.AreEqual(i+1, f.Value);
           }

        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(14)]
        [DataRow("Valet")]
        [DataRow("0")]
        public void TestFaceConstructorException(object o)
        {
            if (o is string s)
            {
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Face(s));
            }
            else if (o is int n)
            {
                Assert.ThrowsException<ArgumentOutOfRangeException>(() => new Face(n));
            }
        }

    }
}