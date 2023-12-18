// See https://aka.ms/new-console-template for more information

using CastleModel;
using ConsoleCastle;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;



ConsoleCard cc = new ConsoleCard();
/*
Column column = new Column();
for (int i = 12; i > 9; i--) 
{ 
    Card cardcol= new Card (i,Card.Suit.CLUB,true);
    column.Push(cardcol);
    
}

Castle castle=new Castle();
castle.Distribute();
cc.Print(castle);
cc.Refresh();
/*
Task.Delay(2000).Wait();
cc.Clear();
cc.Refresh();
*/

CastlePlay game = new CastlePlay();
game.Play();

