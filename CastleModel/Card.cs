using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    public class Face
    {
        public static List<string> acceptedValues = new List<string> { "A", "2", "3", "4", "5", "6", "7", "8", "9", "J", "Q", "K" };
        private int value;
        public int Value { get;private set; }

        public Face(int value)
        {
            if (!(value >= 1 && value <= 13))
            {
                throw new ArgumentOutOfRangeException($"La valeur {value} n’est pas acceptée pour une figure");
            }
            Value = value;
        }

        public Face(string value)
        {
            if (!acceptedValues.Contains(value))
            {
                if (value != "1")
                {
                    throw new ArgumentOutOfRangeException($"La valeur {value} n’est pas acceptée pour une figure");
                    
                }
                Value = 1;   
            }
            Value = acceptedValues.IndexOf(value)+1;
        }

        public override int GetHashCode()
        {
            return Value;
        }

        public override bool Equals(object? objet)
        {
            if (objet is Face f)
            {
                return Value == f.Value;
            }
            return false;
            
        }

        public override string ToString()
        {
            return "La face de la carte est" + acceptedValues[Value-1];
        }









    }
}
