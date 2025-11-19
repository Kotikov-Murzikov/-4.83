
Console.Write("Введите k: ");
double k = Convert.ToDouble(Console.ReadLine());

double t;
t = k % 10;
/*double c2;
c2 = a + c;
double c22;
c22 = b + c;
double i;
i = Math.Pow(a, 2);
double z;
z = Math.Pow(b, 2);
double p;
p = Math.Pow(c, 2);
double o;
o = i + z;
double u;
u = i + p;
double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (t == 1 & t != 11)
{
    Console.WriteLine($"Мы нашли {k} гриб в лесу.");
}
else if ((t == 2 || t == 3 || t == 4) & (t != 12 || t != 13 || t != 14))
{
    Console.WriteLine($"Мы нашли {k} гриба в лесу.");
}
else
{
    Console.WriteLine($"Мы нашли {k} грибов в лесу.");
}