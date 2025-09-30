Console.WriteLine("Введите строку массива:");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите столбец массива:");
int b = Convert.ToInt32(Console.ReadLine());
int[,] arr = new int[a, b];
for (int i = 0; i < a; i++) {
    for (int j = 0; j < b; j++)
    {
        Console.WriteLine($"Введите {i+1} {j+1} элемент:");
        arr[i,j]=Convert.ToInt32(Console.ReadLine());
    }
}
int s = 0;
for (int i = 0; i < a; i++){
    for (int j = 0; j < b; j++)
    {
        if (arr[i,j] < 0 && arr[i, j]%2!=0)
        {
            s+=Math.Abs(arr[i,j]);
        } 
    }
}
Console.WriteLine($"Сумма модулей отрицательных нечетных чисел равна {s}");