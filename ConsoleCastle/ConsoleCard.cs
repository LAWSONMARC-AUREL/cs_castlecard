using CastleModel;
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
            public ConsoleColor Color { get; set; }
            public ConsoleColor BackgroundColor { get; set; }

        }

        public ConsoleCard(int nline=-1,int ncolumns=-1)
        {
            NbColumns = ncolumns;
            NbLines = nline;
            if(ncolumns==-1|| ncolumns > Console.WindowWidth)
            {
                    NbColumns =Console.WindowWidth;
            }
            if(nline==-1|| nline> Console.WindowHeight)
            {
                NbLines=Console.WindowHeight;
            }
            screen = new CharCase?[NbLines,NbColumns];
            Console.SetWindowSize(NbColumns,NbLines);
                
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

        public void Print(string s, int column, int li,ConsoleColor fg = _foregroundColor, ConsoleColor bg = _backgroundColor)
        {
            for (int i = 0, co = column; i < s.Length && co < screen.GetLength(1); ++i, ++co)
            {
                this[li, co] = new CharCase
                {
                    Char = s[i],
                    BackgroundColor = bg,
                    Color = fg
                };
            }
        }

        public void Print(Card? c, int column, int line)
        {
            int li = line;
            int co = column;
            if (c is null)
            {
                ConsoleColor bg = _backgroundColor;
                ConsoleColor fg = _foregroundColor;
                int i;
                // Première ligne
                this[li, co] = new CharCase
                {
                    Char = left_up_corner,
                    Color = fg,
                    BackgroundColor = bg
                };
                for (i = 1; i <= 3; ++i)
                    this[li, co + i] = new CharCase
                    {
                        Char = horiz_corner,
                        Color = fg,
                        BackgroundColor = bg
                    };
                    this[li, co + 4] = new CharCase
                    {
                        Char = right_up_corner,
                        Color = fg,
                        BackgroundColor = bg
                    };
                int j;
                for (i = 1; i <= 3; ++i)
                {
                    for (j = 0; j < 5; ++j)
                    {
                        this[li + i, co + j] = new CharCase
                        {
                            Char = j == 0 || j == 4 ? vert_corner : ' ',
                            Color = fg,
                            BackgroundColor = bg
                        };
                    }
                }
                char car;
                for (i = 0; i <= 4; ++i)
                {
                    if (i == 0) car = left_dwn_corner;
                    else if (i == 4) car = right_dwn_corner;
                    else car = horiz_corner;
                    this[li + 4, co + i] = new CharCase
                    {
                        Char = car,
                        Color = fg,
                        BackgroundColor = bg
                    };
                }
            }
            else
            {
                ConsoleColor forecolor = ConsoleColor.Cyan;
                ConsoleColor bg = ConsoleColor.Black;
                char color = ' ';
                switch (c.Color)
                {
                    case Card.Suit.SPADE:
                        color = _pique;
                        break;
                    case Card.Suit.CLUB:
                        color = _trefle;
                        break;
                    case Card.Suit.HEART:
                        color = _coeur;
                        forecolor = ConsoleColor.Red;
                        break;
                    default:
                        color = _carre;
                        forecolor = ConsoleColor.Red;
                        break;
                }
                string face = c.Figure.ToString();
                string lface = face + " ";
                string rface = " " + face;
                if (c.Figure.Value == 10)
                    lface = rface = face;
                if (!c.Visible) forecolor = ConsoleColor.White;
                char[] car = new char[5];
                for (int i = 0; i <= 4; ++i)
                {
                    if (i == 0)
                    {
                        car[0] = left_up_corner2;
                        car[1] = car[2] = car[3] = horiz_corner2;
                        car[4] = right_up_corner2;
                    }
                    else if (i == 4)
                    {
                        car[0] = left_dwn_corner2;
                        car[4] = right_dwn_corner2;
                        car[1] = car[2] = car[3] = horiz_corner2;
                    }
                    else
                    {
                        car[0] = car[4] = vert_corner2;
                        if (c.Visible)
                        {
                            switch (i)
                            {
                                case 1:
                                    car[1] = lface[0]; car[2] = lface[1];
                                    car[3] = color;
                                    break;
                                case 2:
                                    car[1] = car[3] = ' ';
                                    car[2] = color;
                                    break;
                                case 3:
                                    car[1] = color;
                                    car[2] = rface[0]; car[3] = rface[1];
                                    break;
                            }
                        }
                        else
                        {
                            car[1] = car[2] = car[3] = _background;
                        }
                    }
                    for (int j = 0; j <= 4; ++j)
                    {
                        this[li + i, co + j] = new CharCase
                        {
                            Char = car[j],
                            Color = forecolor,
                            BackgroundColor = bg
                        };
                    }
                }
            }
        }
        public int LastLine
        {
            get
            {
                int li = screen.GetLength(0) - 1;
                bool empty = true;
                while (li > 0 && empty)
                {
                    int co = 0;
                    while (co < screen.GetLength(1) && screen[li, co] is null)
                        ++co;
                    empty = co == screen.GetLength(1);
                    if (empty)
                    {
                        --li;
                    }
                }
                return li;
            }
        }
        public void Refresh()
        {
            Console.Clear();
            ConsoleColor bg_previous = Console.BackgroundColor;
            ConsoleColor previous = Console.ForegroundColor;
            int lastLine = LastLine;
            // Affichage de l'écran !
            for (int li = 0; li <= lastLine; ++li)
            {
                ConsoleColor color = screen[li, 0] is null ? _foregroundColor : screen[li, 0].Color;
                ConsoleColor bg_color = screen[li, 0] is null ? _backgroundColor :
                screen[li, 0].BackgroundColor;
                string s = "";
                for (int co = 0; co < screen.GetLength(1); ++co)
                {
                    if (screen[li, co] is null)
                    {
                        screen[li, co] = new CharCase
                        {
                            Char = ' ',
                            Color = color,
                            BackgroundColor = _backgroundColor
                        };
                    }
                    if (screen[li, co].Color == color && screen[li, co].BackgroundColor == bg_color)
                    {
                        s += screen[li, co].Char;
                    }
                    else
                    {
                        if (s.Length > 0)
                        {
                            Console.ForegroundColor = color;
                            Console.BackgroundColor = bg_color;
                            Console.Write(s);
                        }
                        color = screen[li, co].Color;
                        bg_color = screen[li, co].BackgroundColor;
                        s = screen[li, co].Char.ToString();
                    }
                }
                Console.ForegroundColor = color;
                Console.BackgroundColor = bg_color;
                Console.WriteLine(s);
            }
            Console.WriteLine();
            Console.ForegroundColor = previous;
            Console.BackgroundColor = bg_previous;
        }

        public void Clear()
        {
            for(int i = 0; i < NbLines; ++i)
            {
                for (int j = 0; j < NbColumns; ++j)
                {
                    screen[i, j] = null;
                }
            }
        }

        public void Print(Pile cards,int column,int line)
        {
            if (!cards.Empty)
            {
                Print(cards.Last,column,line);
            }
            else
            {
                Print(null as Card, column, line);
            }
        }

        public  void Print(Column col, int column, int line)
        {  
            
            if (!col.Empty)
            {   IEnumerator<Card> colonne=col.GetEnumerator();
                while (colonne.MoveNext())
                {
                   Print(colonne.Current,column,line);
                    line += 2;
                }
            }
            else
            {
                Print(null as Card, column, line);
            }
        }

        public void Print(Castle castle)
        {
            Print("B1",1,8);
            Print(castle.BaseHeaps[0], 1, 3);

            Print(castle.BaseHeaps[1], 1, 10);
            Print("B2", 1, 15);

            Print(castle.BaseHeaps[2], 43, 3);
            Print("B3", 43, 8);

            Print(castle.BaseHeaps[3], 43, 10);
            Print("B4", 43, 15);

            Print(castle.Columns[0], 7,1);
            Print("C1", 7, 0);

            Print(castle.Columns[1], 13,1);
            Print("C2", 13, 0);

            Print(castle.Columns[2],19,1);
            Print("C3", 19, 0);

            Print(castle.Columns[3], 25, 1);
            Print("C4", 25, 0);

            Print(castle.Columns[4], 31, 1);
            Print("C5", 31, 0);

            Print(castle.Columns[5], 37, 1);
            Print("C6", 37, 0);

            int last = LastLine + 1;

            Print(castle.Deck, 13, last);
            Print("D",13, last-1);

            Print(castle.Heaps[0], 25, last);
            Print("H1", 25, last - 1);

            Print(castle.Heaps[1],31,last);
            Print("H2", 31, last - 1);

            Print(castle.Heaps[2], 37, last);
            Print("H3", 37, last - 1);



        }



    }
}
