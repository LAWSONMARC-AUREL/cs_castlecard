using CastleModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleCastle
{
    public  class CastlePlay
    {
        private Castle castle;
        private ConsoleCard console;

        public CastlePlay(int nline=-1, int ncoloumn = 90)
        {
            console = new ConsoleCard(nline, ncoloumn);
            castle = new Castle();
        }

        public void Play()
        {
            castle.Distribute();
            string ans = "";
            do
            {
                console.Clear();
                Console.Clear();
                console.Print(castle);
                console.Refresh();
                Move? dep = castle.SearchMoveToBaseHeap();
                if(dep is not null)
                {   
                    Thread.Sleep(1000); // Attente d’une seconde, adaptez le temps d’attente si nécessaire…
                    castle.ApplyMove(dep);
                }
                else
                {
                    Console.WriteLine("Faire un deplacement ou STOP");
                    ans = Console.ReadLine().ToUpper();
                    if (!String.IsNullOrEmpty(ans) && !ans.StartsWith("S"))

                    {
                        try
                        {
                            castle.ApplyMove(ans);
                            

                        }
                        catch (Exception)
                        {
                            Console.WriteLine("ceci n est pas un movement");
                            Console.ReadKey();
                        }

                    }

                }
                              
            } while ((!ans.StartsWith("S") && ans!=null) &&!castle.Finished);
            console.Clear();

            console.Print(castle);
            console.Refresh();
        }
    }
}
