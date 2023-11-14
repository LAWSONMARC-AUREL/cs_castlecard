using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastleModel
{
    
    
    
    public class Card
    {
        #region Suit
        public enum Suit : byte
        {
            CLUB = 1,
            SPADE,
            HEART,
            DIAMOND
        }
        #endregion
        #region Face
        public class Face
        {
            public static List<string> acceptedValues = new List<string> { "A", "2", "3", "4", "5", "6", "7", "8", "9", "J", "Q", "K" };
            private int value;
            public int Value { get; private set; }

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
                Value = acceptedValues.IndexOf(value) + 1;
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
                return "La face de la carte est" + acceptedValues[Value - 1];
            }

        }
        #endregion

        #region Card
        public Suit Color { get; set; }
        public Face Figure { get; set; }
        public bool Visible { get; set; }

        public Card(Suit color, Face figure, bool visible)
        {
            Color = color;
            Figure = figure;
            Visible = visible;
        }

        public Card(int face, Suit color,bool visible)
        {
            Color=color;
            Figure = new Face(face);
            Visible= visible;
        }

        public override int GetHashCode()
        {
            return  (Figure.Value-1)*4+(int)Color;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Card c)
            {
                return Color == c.Color && Figure.Value==c.Figure.Value;
            }
            return false;
        }
        public override string ToString()
        {
            return "La carte est de Couleur est un" + " " + Figure + " de " + Color.ToString() + " et est " + Visible;

        }

        
    
        public bool canCover(Card card)
        {
            return card.Figure.Value -this.Figure.Value ==1 && this.Color==card.Color;
        }

    }
        
    #endregion
}
