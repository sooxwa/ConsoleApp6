using System;

//1

//double[] A = new double[5];
//Console.WriteLine("введіть 5 чисел для масиву A");
//for (int i = 0; i < A.Length; i++)
//{
//    A[i] = double.Parse(Console.ReadLine());
//}


//double[,] B = new double[3, 4];
//Random rnd = new Random();
//for (int i = 0; i < 3; i++)
//    for (int j = 0; j < 4; j++)
//        B[i, j] = rnd.NextDouble() * 100; 


//Console.WriteLine("масив A " + string.Join(", ", A));

//Console.WriteLine("масив B");
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//        Console.Write(B[i, j].ToString("0") + "\t");
//    Console.WriteLine();
//}


//double minA = A[0], maxA = A[0], sumA = 0, prodA = 1;
//foreach (var x in A)
//{
//    if (x < minA) minA = x;
//    if (x > maxA) maxA = x;
//    sumA += x;
//    prodA *= x;
//}

//double sumEvenA = 0;
//for (int i = 0; i < A.Length; i++)
//    if (i % 2 == 0) sumEvenA += A[i];

//double sumOddColsB = 0;
//for (int i = 0; i < 3; i++)
//    for (int j = 0; j < 4; j++)
//        if (j % 2 == 1) sumOddColsB += B[i, j];

//Console.WriteLine($"мін. A = {minA} макс. A = {maxA}");
//Console.WriteLine($"сума A = {sumA} добуток A = {prodA}");
//Console.WriteLine($"сума елементів з парними індексами в A = {sumEvenA}");
//Console.WriteLine($"сума непарних стовпців B = {sumOddColsB}");



//2
//int[,] M = new int[5, 5];
//Random rnd = new Random();


//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        M[i, j] = rnd.Next(-100, 101);
//        Console.Write(M[i, j] + "\t");
//    }
//    Console.WriteLine();
//}


//int min = M[0, 0], max = M[0, 0], minIndex = 0, maxIndex = 0;
//int index = 0;

//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        if (M[i, j] < min) { min = M[i, j]; minIndex = index; }
//        if (M[i, j] > max) { max = M[i, j]; maxIndex = index; }
//        index++;
//    }
//}

//Console.WriteLine($"Мін = {min} Макс = {max}");


//int start = Math.Min(minIndex, maxIndex);
//int end = Math.Max(minIndex, maxIndex);

//int sum = 0;
//index = 0;
//for (int i = 0; i < 5; i++)
//    for (int j = 0; j < 5; j++)
//    {
//        if (index > start && index < end)
//            sum += M[i, j];
//        index++;
//    }

//Console.WriteLine("Сума між мін і макс - " + sum);


//3

//Console.Write("ведіть рядок: ");
//string text = Console.ReadLine();

//Console.Write("ведіть зсув  ");
//int shift = int.Parse(Console.ReadLine());

//string encrypted = "";
//foreach (char c in text)
//{
//    if (char.IsLetter(c))
//    {
//        char offset = char.IsUpper(c) ? 'A' : 'a';
//        char newChar = (char)((c + shift - offset) % 26 + offset);
//        encrypted += newChar;
//    }
//    else
//    {
//        encrypted += c;
//    }
//}

//4
//int[,] A = { { 1, 2 }, { 3, 4 } };
//int[,] B = { { 5, 6 }, { 7, 8 } };

//Console.WriteLine("множення A на число 2");
//for (int i = 0; i < 2; i++)
//{
//    for (int j = 0; j < 2; j++)
//        Console.Write(A[i, j] * 2 + "\t");
//    Console.WriteLine();
//}

//Console.WriteLine("додавання матриць");
//for (int i = 0; i < 2; i++)
//{
//    for (int j = 0; j < 2; j++)
//        Console.Write(A[i, j] + B[i, j] + "\t");
//    Console.WriteLine();
//}

//Console.WriteLine("добуток матриць");
//int[,] C = new int[2, 2];
//for (int i = 0; i < 2; i++)
//    for (int j = 0; j < 2; j++)
//        for (int k = 0; k < 2; k++)
//            C[i, j] += A[i, k] * B[k, j];

//for (int i = 0; i < 2; i++)
//{
//    for (int j = 0; j < 2; j++)
//        Console.Write(C[i, j] + "\t");
//    Console.WriteLine();
//}


//5

//Console.Write("ведіть вираз наприклад 2+3*4 ");
//string expr = Console.ReadLine();

//try
//{
//    double result = Convert.ToDouble(new System.Data.DataTable().Compute(expr, ""));
//    Console.WriteLine("пезультат: " + result);
//}
//catch
//{
//    Console.WriteLine("помилка у виразі");
//}

//6
//Console.WriteLine("введіть текст");
//string text = Console.ReadLine();

//string[] sentences = text.Split(new char[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
//string result = "";

//foreach (string s in sentences)
//{
//    string sentence = s.Trim();
//    if (sentence.Length > 0)
//    {
//        string newSentence = char.ToUpper(sentence[0]) + sentence.Substring(1);
//        result += newSentence + ". ";
//    }
//}

//Console.WriteLine("результат " + result.Trim());

//7
//Console.WriteLine("ведіть текст");
//string text = Console.ReadLine();

//Console.Write("ведіть неприпустиме слово ");
//string badWord = Console.ReadLine();

//string replacement = new string('*', badWord.Length);

//int count = 0;
//string[] words = text.Split(' ');

//for (int i = 0; i < words.Length; i++)
//{
//    if (words[i].Equals(badWord, StringComparison.OrdinalIgnoreCase))
//    {
//        words[i] = replacement;
//        count++;
//    }
//}

//string newText = string.Join(" ", words);

//Console.WriteLine("\nрезультат");
//Console.WriteLine(newText);
//Console.WriteLine($"\nстатистика {count} замін слова {badWord}");

