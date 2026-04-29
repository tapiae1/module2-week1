using System.Formats.Asn1;
using System.Runtime.Serialization;
using System.Transactions;
Console.OutputEncoding = System.Text.Encoding.UTF8;
// ASCII art credit: https://emojicombos.com/hot-dog-ascii-art
string hamburgerAscii = @"
⠀⠀⠀⠀⠀⠀⠀⣀⣤⣶⣶⣿⣿⣿⣿⣿⣿⠿⠷⣶⣦⣄⡀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⢀⣴⣿⣿⣿⣿⣯⣀⣹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣄⠀⠀⠀⠀⠀
⠀⠀⠀⢠⣿⠿⠿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣁⣈⣽⣿⣷⡀⠀⠀⠀
⠀⠀⠀⣿⣿⣶⣴⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠿⢿⣧⠀⠀⠀
⠀⠀⠀⠛⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠧⠤⠾⠿⠿⠿⠿⠿⠷⠶⠾⠟⠀⠀⠀
⠀⠀⠀⢶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⠶⠶⠀⠀⠀
⠀⠀⣠⣤⣤⣤⣤⣤⣤⣄⣀⣀⣈⣉⣉⣉⣀⣀⣀⣀⣀⣠⣤⣤⣤⣤⣤⣄⠀⠀
⠀⠀⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠀⠀
⠀⠀⢀⣤⣭⠉⠉⠉⢉⣉⡉⠉⠉⠉⣉⣉⠉⠉⠉⢉⣉⠉⠉⠉⢉⣭⣄⠀⠀⠀
⠀⠰⡟⠁⠈⢷⣤⣴⠟⠉⠻⣄⣠⡾⠋⠙⠳⣤⣴⠟⠉⠳⣦⣠⡾⠃⠙⢷⡄⠀
⠀⠀⠀⢀⣀⣀⣉⡀⠀⠀⠀⠈⠉⠀⠀⠀⣀⣈⣁⣀⣀⣀⣀⣉⣀⣀⠀⠀⠀⠀
⠀⠀⠀⠛⠛⠛⠛⠛⠛⠻⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠛⠛⠛⠛⠛⠛⠛⠃⠀⠀
⠀⠀⠀⢸⣿⣿⣿⣿⣷⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣶⣿⣿⣿⣿⣿⣿⣿⠀⠀⠀
";


string hotdogAscii = @"
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣾⣿⠟⠋⠙⠻⣦⡀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣾⣿⠟⠁⠀⢀⡀⠀⠘⠇⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣴⣿⠟⢁⣤⡾⠛⠋⣴⣿⣷⣄⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣤⣾⡿⠋⠀⢀⣾⠃⠀⣠⣾⣿⣿⣿⡟⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣠⣴⣾⣿⠟⢉⣀⣀⣤⡾⠃⣠⣾⣿⣿⣿⣿⠟⠁⠀
⠀⠀⠀⠀⠀⣀⣠⣴⣾⣿⣿⠟⠋⣠⡾⠛⠉⠉⠁⣠⣾⣿⣿⣿⣿⣿⠃⠀⠀⠀
⠀⠀⢰⣾⣿⣿⣿⠿⠛⠉⠀⠀⣰⡟⠀⠀⢀⣤⣾⣿⣿⣿⣿⣿⠟⠁⠀⠀⠀⠀
⠀⢠⡿⠛⠉⢉⡴⠒⠒⠒⠚⠛⠉⣀⣤⣶⣿⣿⣿⣿⣿⡿⠋⠁⠀⠀⠀⠀⠀⠀
⠀⢿⡇⠀⠠⠟⠀⢀⣀⣤⣴⣾⣿⣿⣿⣿⣿⣿⣿⠟⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠈⢷⡄⢀⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠟⠋⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠈⢿⣿⣿⣿⣿⣿⠿⠟⠋⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
";

string sandwichAscii = @"
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡖⠉⠉⠙⠒⠦⢤⣀⡀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣸⠦⡀⠀⠀⠀⠀⠀⠀⠉⠙⠲⢄⡀⠀⠀⠀
⠀⠀⠀⠀⠀⣀⡠⠤⠒⠊⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠲⣄⠀
⣤⠤⠒⠊⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⢳
⢹⠉⠢⢄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣄⡀⠀⠀⠀⢠
⠈⢳⢄⡀⠉⠢⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡠⠤⠒⠉⠀⣈⡉⠉⠉⡹
⠀⢈⡷⣌⠐⢄⡀⠑⢦⡀⠀⠀⠀⠀⠀⣀⠤⠒⠈⠁⣀⢤⢔⣒⠩⠜⠹⠛⡝⢦
⢰⡚⢑⠆⠙⠢⢌⠶⢄⠈⠲⡀⢠⠔⠉⣀⠤⣔⠮⣋⣀⠼⠂⠒⠂⣁⠥⠮⠕⡿
⠀⢸⠛⠶⡤⢀⡀⠀⢈⠟⢦⡈⢁⡶⠭⠔⠊⡥⠜⠀⢸⡤⠤⠔⢊⣠⠤⠦⠴⠁
⠀⠀⠑⠤⣌⠑⢬⡑⠋⠀⢠⣉⣉⠤⠤⠒⠒⠁⣀⣠⣊⠤⠖⠋⠁⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠙⢦⡈⠢⠒⠭⢥⣀⣀⠠⢄⣲⠽⠚⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠈⠢⣄⡀⣤⠤⠖⠊⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
";



string askFood()
{
    string[] foods = [ "hamburger", "hotdog", "sandwich" ];

    Console.WriteLine("Out of these foods, which one do you want?\n"); 
    
    for (int i = 0; i < foods.Length; i++)
    {
        Console.Write($"{foods[i]} ");
    }
    Console.WriteLine("");
    string answer = Console.ReadLine(); 
    return answer;
}

void serveFood(string food)
{
    Console.WriteLine($"\n\nHere is your {food}"); 

    string art = food switch
    {
        "hamburger" => hamburgerAscii,
        "hotdog" => hotdogAscii,
        "sandwich" => sandwichAscii,
        _ => "we don't serve that."
    };
    Console.WriteLine(art);
}

string food = askFood();
serveFood(food); 