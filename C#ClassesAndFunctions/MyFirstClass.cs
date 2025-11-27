namespace C_ClassesAndFunctions;

public class MyFirstClass
{
    public int ClassNumber;

    private string CustomName;

    public DateTime CreationDate;

    public void SetName(string name)
    {
        this.CustomName = name;
    }

    public string GetName()
    {
        return CustomName;
    }
}

public static class SimpleCalculationsCalculator
{
    public static void MinMax(List<int> ints)
    {
        if (ints.Count == 0) return;

        int max = ints[0];
        int min = ints[0];

        for (int i = 1; i < ints.Count; i++)
        {
            if(max < ints[i])
            {
                max = ints[i];
            }
            if(min > ints[i])
            {
                min = ints[i];
            }
        }

        Console.WriteLine("Min: " + min);
        Console.WriteLine("Max: " + max);
    }

    public static int Sum(List<int> ints)
    {
        int sum = 0;
        for (int i = 0; i < ints.Count; i++)
        {
            sum += ints[i];
        }
        Console.WriteLine(sum);
        return sum;
    }

    public static int Multiplication(List<int> ints)
    {
        int mul = 1;
        for (int i = 0; i < ints.Count; i++)
        {
            mul *= ints[i];
        }
        Console.WriteLine(mul);
        return mul;
    }

    public static int Count(List<int> ints)
    {
        return ints.Count;
    }

    public static float Avg(List<int> ints)
    {
        Console.WriteLine(ints.Sum() / ints.Count);
        return ints.Sum() / ints.Count;
    }
}


public static class Sorter
{
    public static int[] BubbleSort(int[] list)
    {
        int size = list.Length;
        if (size == 0) return Array.Empty<int>();

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                if(list[i] > list[j])
                {
                    var temp = list[j];
                    list[j] = list[i];
                    list[i] = temp;
                }
            }
        }

        return list;
    }
}

public class TaskSolver
{
    public static List<int> LoadIntoArray(string str)
    {
        List<int> arr = new();
        int start = 0;
        for (int i = 0; i < str.Length; i++)
        {
            if (str[i] == ',')
            {
                string sub = str.Substring(start, i - start);

                arr.Add(int.Parse(sub));
                start = i + 1;
            }
        }
        return arr;
    }
}