// C# classes and functions
using C_ClassesAndFunctions;
using Inheritance;
using System.Collections.Generic;
using System.IO;

// Lists

//List<int> list = new List<int>();

//var list2 = new List<int>();

//// Declaration
//MyFirstClass class1 = new MyFirstClass();


//// Short declaration
//MyFirstClass class2 = new();

//var class3 = new MyFirstClass();


//// Accessing class members

//class1.ClassNumber = 1;
//class1.SetName("Adam");
//Console.WriteLine(class1.GetName());
//class1.CreationDate = DateTime.Now;
//Console.WriteLine(class1.CreationDate);

// why ClassNumber and CustomName are not visible?
// How to access them?



// Tasks
// Task 0 - Zrób klasę SimpleOperationsCalculator
// Dodaj pola - id, List<int>.

//calculator.id = 10;
//calculator.ints = new() { 3, 4, 5, 6, 7, 8, 9, 10, 2, 12, 31, 23, 42, 53, 6, 5, 5 };
//calculator.ints.Add(3013);

//Console.WriteLine("Int:" + calculator.id);
//string s = "";
//for (int i = 0; i < calculator.ints.Count; i++)
//{
//    s += calculator.ints[i];
//}

//Console.WriteLine("List: " + s);


// Task 1 - Stwórz metodę, która robi minmax
// Klasa ma korzystać z pola swojej klasy aby załadować listę.
// Dodaj zabezpieczenia przed pustą listą.

//SimpleCalculationsCalculator.MinMax(new() { 3, 4, 5, 6, 7, 8, 9, 10, 2, 12, 31, 23, 42, 53, 6, 5, 5 });


// Task 2 - Dodać metody sumujące, mnożące, liczące średnią arytmetyczną,
// liczące ilość elementów w liście tej klasy



// Task 3 - Statyczne klasy -> zmienić klasę na statyczną
// i dodać parametr lista, z której liczymy min max.

//var str = File.ReadAllText("C:/array.txt");


//Console.WriteLine("Załadowany tekst");
//Console.WriteLine(str);


// Task 4 - Sortowanie bąbelkowe -> wyjaśnię i pokaże jak działa
// Problem sortowania jest szalenie ważny, pojawia się na maturze z informatyki
// większość zajęć z algorytmów jest poświęcona sortowaniu
// Sortowanie pojawia się bardzo często i jest szeroko wykorzystywane
// w grach, aplikacjach biznesowych, programach statystycznych itd.


//int[] arr = [5, 2, 3, 5, 1, 23, 3, 4, 5];

//Sorter.BubbleSort(arr);
//string result = "";
//for (int i = arr.Length - 1; i >= 0; i--)
//{
//    result += arr[i] + " ";
//}

//Console.WriteLine(result);



// 13/11/2025

// Task 0 - załaduj plik array.txt do programu. Skorzystaj z File.ReadAllText(string pathToFile);

//var str = File.ReadAllText("C:/array.txt");


//// Task 1 - zamień string na tablice int. wykorzystaj substr oraz find

//var arr = TaskSolver.LoadIntoArray(str);


//foreach (int i in arr)
//{
//    Console.WriteLine(i);
//}

////Task 1.5 - to samo ale wykorzystaj metodę split


//var res = str.Split(',');
//arr.Clear();
//foreach (var item in res)
//{
//    arr.Add(int.Parse(item));
//    Console.WriteLine(item);
//}


//// Task 2 - policz max, min, średnią, sumę, iloczyn wszytkich elementów tablicy

//int max = arr[0];
//int min = arr[0];
//int sum = arr[0];
//float avg = 0;
//int mul = arr[0];

//for(int i = 1; i < arr.Count; i++)
//{
//    if (arr[i] > max)
//    {
//        max = arr[i];
//    }
//    if (arr[i] < min)
//    {
//        min = arr[i];
//    }

//    sum += arr[i];
//    mul *= arr[i];
//}

//avg = sum / arr.Count;


//Console.WriteLine("Max " + max);
//Console.WriteLine("Min " + min);
//Console.WriteLine("Sum " + sum);
//Console.WriteLine("Avg " + avg);
//Console.WriteLine("Mul " + mul);




//Task 3 - posortuj tablicę za pomocą sortowania bąbelkowego







// 27.11.2025

// Dziedziczenie  -  praktyczny przykład do tworzenia gier



Soldier soldier = new Soldier();

soldier.InitSoldier(5, 3, "Soldier", 2);

soldier.TakeDamage(6);

soldier.PrintStatus();

// Task 0 - Dodaj metodę PrintStatus do klasy Unit, która wyświetla informacje o jednostce. -> Done

// Task 0.5 - Dodaj przeładowanie metody PrintStatus dla żołnieża, aby dodatkowo wyświetlały jego punkty pancerza. -> Done

// Task 1 - stwórz enum zaklęć oraz klasę Spell, która zawiera jego nazwę, koszt many oraz efekt - efekt to liczba całkowita ujemna albo dodatnia. -> Done

Spell spell1 = new Spell()
{
    name = Spells.Fireball,
    cost = 3,
    effect = -3
};

Spell spell2 = new Spell()
{
    name = Spells.Heal,
    cost = 4,
    effect = 2
};

List<Spell> spells = [spell1, spell2];

// Task 2 - stwórz klasę Mage, która dziedzicy po klasie Unit i posiada dodatkowo 2 pola: mana oraz listę zaklęć (listę klasy Spell). -> Done


Mage mage = new Mage();

mage.InitMage(3, 1, "Mage", 10, spells);

// Task 3 - wzbogać klasę Unit o metodę ProcessInput, która wywołuje metodę Heal bądź TakeDamage w zależności od parametru int (dodatnie lub ujemne)

//Task 4 - dodaj Metodę CastSpell dla maga oraz DealDamage dla żołnieża, jako parametr otrzymują obiekt klasy Unit.
// Dla maga wywołanie zaklęcia zmniejsza jego manę. Upewnij się, czy mag może wywołać zaklęcie sprawdzając obecny stan many




UnitHandler handler = new();

handler.WhatIsThisUnit(soldier);

handler.WhatIsThisUnit(mage);