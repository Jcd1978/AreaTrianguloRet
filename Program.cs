double a, b, h;

Console.Clear();

Console.ForegroundColor = ConsoleColor.Blue;
Console.Write("Base..: ");
Console.ForegroundColor = ConsoleColor.Red;
b = Convert.ToDouble(Console.ReadLine());

Console.ForegroundColor = ConsoleColor.Blue;
Console.Write("\nAltura..: ");
Console.ForegroundColor = ConsoleColor.Red;
h = Convert.ToDouble(Console.ReadLine());

a = (b * h) / 2;

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine($"Área..: {a:N3} ");
Console.ResetColor();