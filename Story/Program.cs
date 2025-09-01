// bool isAlive = true;
// isAlive = 16 > 6;
// isAlive = 16 < 6;
// isAlive = 16 != 6;
// isAlive = 16 == 6;

Console.WriteLine("Vad heter du?");
string name = Console.ReadLine();

if (name == "Micke")
{
  Console.WriteLine("Väldigt välkommen!");
}
else if (name == "Martin")
{
  Console.WriteLine("Lite välkommen!");
}
else
{
  Console.WriteLine("Du är dum och luktar illa!");
}



Console.ReadLine();