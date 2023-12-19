using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CastleModel
{
    public class Move
    {
        public enum PileName
        {
            COLUMN,
            DECK,
            HEAP,
            BASEHEAP,

        }

        public class Pile
        {
            public PileName Name { get; set; }
            public int? Number { get; set; }

            


        }
        public Move.Pile From { get; set; }
        public Move.Pile? To { get; set; }

        public Move(string s)
        {
            s= s.ToUpper().Trim();
            //Regex regex = new Regex(@"^(?<Pile1>D)$|^(?<Pile1>H)(?<n1>[1-3])\s+(?<Pile2>[BC])$|^(?<Pile1>C)(?<n1>[1-6])\s+(?<Pile2>[CB])$");
            Regex regex = new Regex(@"^(?<Pile1>D)$|^(?<Pile1>H)(?<n1>[1-3])$|^(?<Pile1>C)(?<n1>[1-6])$");
            Match match = regex.Match(s);
            if (!match.Success)
            {
                throw new ArgumentException("Déplacement non reconnu dans la chaîne");
            }
            if (match.Groups["Pile1"].Value == "D")
            {
                From = new Pile { Name = PileName.DECK, Number = 1 };
                To = null;
            }
            else
            {
                int nb = match.Groups["n1"].Value[0]-'0'; // Le nombre n’est constitué que d’un chiffre
                switch (match.Groups["Pile1"].Value)
                {
                    case "H":
                        From = new Pile { Name = PileName.HEAP, Number = nb };
                        break;
                    case "C":
                        From = new Pile { Name = PileName.COLUMN, Number = nb };
                        break;
                }
                /*
                switch (match.Groups["Pile2"].Value)
                {
                    case "B":
                        To = new Pile { Name = PileName.BASEHEAP, Number = null };
                        break;
                    case "C":
                        To = new Pile { Name = PileName.COLUMN, Number = null };
                        break;
                }
                */
            }   

        }

        public Move(CastleModel.Pile src_pile, CastleModel.Pile des_pile)
        {
            From = src_pile.MovePile;
            To = des_pile.MovePile;
        }
    }
}
