Console.OutputEncoding = System.Text.Encoding.UTF8;
Random rnd = new Random();

Console.Write("Введіть N: ");
int N = int.Parse(Console.ReadLine());

List<int> numbers = new List<int>();

for (int i = 0; i < N; i++)
{
    numbers.Add(rnd.Next(1, 51));
}

Console.WriteLine("Початкова колекція:");
foreach (int x in numbers)
{
    Console.Write(x + " ");
}

int min = numbers[0]; int index = 0;

for (int i = 1; i < numbers.Count; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
        index = i;
    }
}

numbers.RemoveAt(index);

Console.WriteLine("\nКолекція після видалення:");
foreach (int x in numbers) { Console.Write(x + " "); }