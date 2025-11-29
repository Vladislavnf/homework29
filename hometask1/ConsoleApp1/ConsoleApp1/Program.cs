Random rnd = new Random();

double[] A = new double[5];
Console.WriteLine("Введіть 5 елементів масиву A:");

for (int i = 0; i < A.Length; i++)
{
    Console.Write($"A[{i}] = ");
    A[i] = double.Parse(Console.ReadLine());
}


double[,] B = new double[3, 4];

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
    {
        B[i, j] = rnd.NextDouble() * 100;
    }
}


Console.WriteLine("\nМасив A:");
foreach (var x in A) Console.Write(x + " ");
Console.WriteLine("\n\nМатриця B:");
for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 4; j++)
        Console.Write($"{B[i, j]:F2}  ");
    Console.WriteLine();
}


double max = A.Max();
double min = A.Min();
double sum = A.Sum();
double product = A.Aggregate(1.0, (p, x) => p * x);

foreach (var x in B)
{
    if (x > max) max = x;
    if (x < min) min = x;
    sum += x;
    product *= x;
}

double sumEvenA = A.Where(x => ((int)x) % 2 == 0).Sum();

double sumOddColsB = 0;
for (int j = 1; j < 4; j += 2)
    for (int i = 0; i < 3; i++)
        sumOddColsB += B[i, j];

Console.WriteLine($"\nМаксимум: {max}");
Console.WriteLine($"Мінімум: {min}");
Console.WriteLine($"Загальна сума: {sum}");
Console.WriteLine($"Загальний добуток: {product}");
Console.WriteLine($"Сума парних елементів A: {sumEvenA}");
Console.WriteLine($"Сума непарних стовпців B: {sumOddColsB}");

//--------Task2-----------
Random rnd = new Random();
int[,] arr = new int[5, 5];

for (int i = 0; i < 5; i++)
    for (int j = 0; j < 5; j++)
        arr[i, j] = rnd.Next(-100, 101);

int min = arr[0, 0], max = arr[0, 0], minPos = 0, maxPos = 0;

int index = 0;
foreach (var x in arr)
{
    if (x < min) { min = x; minPos = index; }
    if (x > max) { max = x; maxPos = index; }
    index++;
}

if (minPos > maxPos)
{
    int t = minPos; minPos = maxPos; maxPos = t;
}

int sum = 0;
index = 0;

foreach (var x in arr)
{
    if (index > minPos && index < maxPos)
        sum += x;
    index++;
}

Console.WriteLine($"Сума між min={min} і max={max} = {sum}");
//---------task3-----------
int[,] MulScalar(int[,] A, int k)
{
    int n = A.GetLength(0), m = A.GetLength(1);
    int[,] R = new int[n, m];

    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            R[i, j] = A[i, j] * k;

    return R;
}

// Додавання матриць
int[,] Add(int[,] A, int[,] B)
{
    int n = A.GetLength(0), m = A.GetLength(1);
    int[,] R = new int[n, m];

    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            R[i, j] = A[i, j] + B[i, j];

    return R;
}

// Множення матриць
int[,] Mul(int[,] A, int[,] B)
{
    int n = A.GetLength(0);
    int m = B.GetLength(1);
    int common = A.GetLength(1);

    int[,] R = new int[n, m];

    for (int i = 0; i < n; i++)
        for (int j = 0; j < m; j++)
            for (int k = 0; k < common; k++)
                R[i, j] += A[i, k] * B[k, j];

    return R;
}
//--------task4------
Console.Write("Введіть арифметичний вираз: ");
string expr = Console.ReadLine();

string[] parts = expr.Split(new char[] { '+', '-' });
int result = int.Parse(parts[0]);

int index = parts[0].Length;

for (int i = 1; i < parts.Length; i++)
{
    char op = expr[index];
    int value = int.Parse(parts[i]);

    if (op == '+') result += value;
    else result -= value;

    index += parts[i].Length + 1;
}

Console.WriteLine("Результат = " + result);