using System.Collections.Generic;
// Dictionary<string, int> frequencies = new Dictionary<string, int>();

// frequencies.Add("код", 2);
// frequencies.Add("тест", 1);

// Console.WriteLine(frequencies.Count);
// Console.WriteLine(frequencies["код"]);

// frequencies["код"] = 3;
// frequencies["план"] = 1;

// Console.WriteLine(frequencies["код"]);
// Console.WriteLine(frequencies.Count);





// Dictionary<string, int> repeated = new Dictionary<string, int>();
// repeated.Add("код", 1);
// repeated["код"] = 2;
// Console.WriteLine(repeated["код"]);
// Console.WriteLine(repeated.Count);





// Dictionary<string, int> lookup = new Dictionary<string, int>
// {
//     { "код", 2 },
//     { "тест", 1 }
// };

// Console.WriteLine(lookup.ContainsKey("код"));
// Console.WriteLine(lookup.ContainsKey("план"));


// if (lookup.TryGetValue("код", out int count))
// {
//    Console.WriteLine($"Найдено: {count}");
// }
// else
// {
//    Console.WriteLine("Слово не найдено");
// }



// void PrintFrequencies(Dictionary<string, int> frequencies)
// {
//    if (frequencies.Count == 0)
//    {
//       Console.WriteLine("Нет слов для анализа");
//       return;
//    }

//    foreach (KeyValuePair<string, int> entry in frequencies)
//    {
//       Console.WriteLine($"{entry.Key}: {entry.Value}");
//    }
// }
// PrintFrequencies(lookup);



// Console.WriteLine(lookup.Remove("тест"));
// Console.WriteLine(lookup.Remove("план"));
// Console.WriteLine(lookup.Count);

// lookup.Clear();
// Console.WriteLine(lookup.Count);



// Dictionary<string, int> checkedWords = new Dictionary<string, int>
// {
//     { "код", 2 }
// };

// Console.WriteLine(checkedWords["план"]);



// HashSet<string> uniqueWords = new HashSet<string>();

// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Add("тест"));
// Console.WriteLine(uniqueWords.Add("код"));
// Console.WriteLine(uniqueWords.Count);




// Console.WriteLine(uniqueWords.Contains("код"));
// Console.WriteLine(uniqueWords.Contains("план"));
// Console.WriteLine(uniqueWords.Remove("тест"));
// Console.WriteLine(uniqueWords.Remove("план"));
// Console.WriteLine(uniqueWords.Count);

// uniqueWords.Clear();
// Console.WriteLine(uniqueWords.Count);



// string[] words = { "код", "код", "тест" };
// HashSet<string> unique = new HashSet<string>(words);

// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Разных слов: {unique.Count}");






// Dictionary<string, int> testFrequencies = new Dictionary<string, int>();

// AddWord(testFrequencies, "код");
// AddWord(testFrequencies, "тест");
// AddWord(testFrequencies, "код");

// PrintFrequencies(testFrequencies);
// Console.WriteLine(testFrequencies.Count);


// int SumFrequencies(Dictionary<string, int> frequencies)
// {
//    int sum = 0;
//    foreach (KeyValuePair<string, int> entry in frequencies)
//    {
//       sum += entry.Value;
//    }

//    return sum;
// }



// void AddWord(Dictionary<string, int> frequencies, string word)





// HashSet<string> first = new HashSet<string> { "код", "тест" };
// HashSet<string> second = new HashSet<string> { "тест", "план" };


// HashSet<string> union = new HashSet<string>(first);
// union.UnionWith(second);

// Console.WriteLine("Объединение:");
// foreach (string a in union)
// {
//     Console.WriteLine(a);
// }


// HashSet<string> intersection = new HashSet<string>(first);
// intersection.IntersectWith(second);

// Console.WriteLine("Пересечение:");
// foreach (string b in intersection)
// {
//     Console.WriteLine(b);
// }


// HashSet<string> difference = new HashSet<string>(first);
// difference.ExceptWith(second);

// Console.WriteLine("Разность:");
// foreach (string c in difference)
// {
//     Console.WriteLine(c);
// }


   HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Слово для добавления в исключения: ");
string a = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Add(a))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}


Console.Write("Слово для удаления из исключений: ");
string b = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
if (excludedWords.Remove(b))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}
Console.WriteLine($"Количество исключений: {excludedWords.Count}");


Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);


Dictionary<string, int> frequencies = new Dictionary<string, int>();

foreach (string w in words)
{
    if (!excludedWords.Contains(w))
    {
        AddWord(frequencies, w);
    }
}


int total = words.Length;
int counted = SumFrequencies(frequencies);
int skipped = total - counted;

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {total}");
Console.WriteLine($"Пропущено слов: {skipped}");
Console.WriteLine($"Учтено слов: {counted}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);


Console.WriteLine();
Console.Write("Слово для поиска: ");
string c = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (frequencies.TryGetValue(c, out int d))
{
    Console.WriteLine($"Количество вхождений: {d}");
}
else
{
    Console.WriteLine("Слово не найдено");
}


void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }

    return sum;
}
