using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCastle
{
    public class ConsoleCard
    {
        private const char left_up_corner = '\u250C';
        private const char horiz_corner = '\u2500';
        private const char right_up_corner = '\u2510';
        private const char vert_corner = '\u2502';
        private const char left_dwn_corner = '\u2514';
        private const char right_dwn_corner = '\u2518';
        private const char left_up_corner2 = '\u2554';
        private const char horiz_corner2 = '\u2550';
        private const char right_up_corner2 = '\u2557';
        private const char vert_corner2 = '\u2551';
        private const char left_dwn_corner2 = '\u255A';
        private const char right_dwn_corner2 = '\u255D';
        private const char _background = '\u2592';
        private const char _trefle = '\u2663';
        private const char _coeur = '\u2665';
        private const char _carre = '\u2666';
        private const char _pique = '\u2660';
        public const int LARGEUR = 5;
        public const int HAUTEUR = 5;
        private const ConsoleColor _backgroundColor = ConsoleColor.DarkGreen;
        private const ConsoleColor _foregroundColor = ConsoleColor.Black;

        private CharCase?[,] screen; 
        public int NbLines { get; private set; }
        public int NbColumns{ get; private set; }
        public class CharCase
        {
            public char Char { get; set; }
            public ConsoleColor Console { get; set; }
            public ConsoleColor Background { get; set; }

        }

        public ConsoleCard(int nline=-1,int ncolumns=-1)
        {
            NbColumns = ncolumns;
            NbLines = nline;
            if(ncolumns==-1|| ncolumns > Console.WindowHeight)
            {
                    NbColumns =Console.WindowHeight;
            }
            if(nline==-1|| nline> Console.WindowWidth)
            {
                NbLines=Console.WindowWidth;
            }
                
        }
        public CharCase? this[int li, int co]
        {
            get {
                try
                {
                    return screen[li,co];
                }
                catch (Exception) { return null; }
                
            }
            set
            {
                try
                {
                    screen[li,co] = value;
                }
                catch (Exception) { };
            }
            
        }
    }
}
