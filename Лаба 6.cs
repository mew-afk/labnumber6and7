Console.WriteLine("Перестановка чередования отрицательных и положительных чисел массива.");
Console.WriteLine("Введите четное чисело длины массива:");
int a = Convert.ToInt32(Console.ReadLine());    
int[] array = new int[a];
for (int i = 0; i < a; i++)
{
    Console.WriteLine($"Введите {i+1} элемент:");
    array[i]=Convert.ToInt32(Console.ReadLine());

}
for (int i = 0; i < a; i+=2)
{
    int b = array[i];
    array[i]=array[i+1];
    array[i+1] = b;
}
for (int i = 0; i < a; i++)
{
    Console.WriteLine(array[i]);
}