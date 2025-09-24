    int hp = 40; 
    Console.WriteLine($"Du har {hp} HP");
int monsterHp = 55;
bool running = true;
while (running)

{
    Console.Write(">");

    string input = Console.ReadLine();

    if (input == "attack")
    {
        int monsterdamage = Random.Shared.Next(11);
        int playerdamage = Random.Shared.Next(6);
        Console.WriteLine($"Du attackerar monstret. -{monsterdamage} på monstret.");
        monsterHp -= monsterdamage;
        Console.WriteLine($"Monstret slår tillbaka. -{playerdamage} på dig.");
        hp -= playerdamage;
    }
    else if (input == "hälsa")
    {
        Console.WriteLine($"Du har {hp} HP kvar");
    }
    else if (input == "!help")
    {
        Console.WriteLine("De kommandon som finns är -attack- -heal- -hälsa- eller -quit- om du vill avsluta.");
    }
    else if (input == "heal")
    {
        int läka = Random.Shared.Next(5);
        Console.WriteLine($"Du läker dig, +{läka} HP");
        hp += läka;
    }
    else if (input == "quit") running = false;
    else Console.WriteLine($"du skrev en okänd input! Skriv !help för mer information");
    if (hp <= 0)
    {
        Console.WriteLine("Du dog. Bra spelat!");
        Console.ReadLine();
        running = false;
    }
    else if (monsterHp <= 0)
    {
        Console.WriteLine("""                 
                ."-,.__
                 `.     `.  ,
              .--'  .._,'"-' `.
             .    .'         `'
             `.   /          ,'
               `  '--.   ,-"'
                `"`   |  \
                   -. \, |
                    `--Y.'      ___.
                         \     L._, \
               _.,        `.   <  <\                _
             ,' '           `, `.   | \            ( `
          ../, `.            `  |    .\`.           \ \_
         ,' ,..  .           _.,'    ||\l            )  '".
        , ,'   \           ,'.-.`-._,'  |           .  _._`.
      ,' /      \ \        `' ' `--/   | \          / /   ..\
    .'  /        \ .         |\__ - _ ,'` `        / /     `.`.
    |  '          ..         `-...-"  |  `-'      / /        . `.
    | /           |L__           |    |          / /          `. `.
   , /            .   .          |    |         / /             ` `
  / /          ,. ,`._ `-_       |    |  _   ,-' /               ` \
 / .           \"`_/. `-_ \_,.  ,'    +-' `-'  _,        ..,-.    \`.
.  '         .-f    ,'   `    '.       \__.---'     _   .'   '     \ \
' /          `.'    l     .' /          \..      ,_|/   `.  ,'`     L`
|'      _.-""` `.    \ _,'  `            \ `.___`.'"`-.  , |   |    | \
||    ,'      `. `.   '       _,...._        `  |    `/ '  |   '     .|
||  ,'          `. ;.,.---' ,'       `.   `.. `-'  .-' /_ .'    ;_   ||
|| '              V      / /           `   | `   ,'   ,' '.    !  `. ||
||/            _,-------7 '              . |  `-'    l         /    `||
. |          ,' .-   ,' ||               | .-.        `.      .'     ||
 `'        ,'    `".'    |               |    `.        '. -.'       `'
          /      ,'      |               |,'    \-.._,.'/'
          .     /        .               .       \    .''
        .`.    |         `.             /         :_,'.'
          \ `...\   _     ,'-.        .'         /_.-'
           `-.__ `,  `'   .  _.>----''.  _  __  /
                .'        /"'          |  "'   '_
               /_|.-'\ ,".             '.'`__'-( \
                 / ,"'"\,'               `/  `-.|"  
""");

        Console.WriteLine("Du dödade monstret, bra jobbat!");
        Console.ReadLine();

        running = false; 

    }

}
