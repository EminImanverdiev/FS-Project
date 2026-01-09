int[] numbers = {12,6542432,18,423434,7,84239,23,45,67,94234230 };



Sort(numbers);




static void Sort(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        for (int j = i + 1; j < arr.Length; j++)
        {
            if (arr[i] > arr[j])
            {
                int number = arr[i];
                arr[i] = arr[j];
                arr[j] = number;
            }

        }
    }
    foreach (var number in arr)
    {
        Console.WriteLine(number);
    }
}


