// See https://aka.ms/new-console-template for more information

using CastleModel;
using ConsoleCastle;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Card card1 = new Card(13,Card.Suit.CLUB,true);
ConsoleCard cc = new ConsoleCard();
Column column = new Column();
for (int i = 12; i > 9; i--) 
{ 
    Card cardcol= new Card (i,Card.Suit.CLUB,true);
    column.push(cardcol);
    
}
cc.Print(column, 2, 5);
cc.Refresh();

Task.Delay(2000).Wait();
cc.Clear();
cc.Refresh();

