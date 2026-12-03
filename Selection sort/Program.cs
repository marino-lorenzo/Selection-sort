int[] v = new int[Random.Shared.Next(1, 101)];
int min, posMin;

Console.WriteLine("Array non ordinato:");
for (int i = 0; i < v.Length; i++)
{
    v[i] = Random.Shared.Next(1, 101);
    Console.Write(v[i] + " ");
}

for (int i = 0; i < v.Length - 1; i++)
{
    min = v[i];
    posMin = i;

    for (int j = i + 1; j < v.Length; j++)
    {
        if (v[j] < min)
        {
            min = v[j];
            posMin = j;
        }
    }
    v[posMin] = v[i];
    v[i] = min;
}

Console.WriteLine("\nArray ordinato:");
for (int i = 0; i < v.Length; i++)
{
    Console.Write(v[i] + " ");
}


