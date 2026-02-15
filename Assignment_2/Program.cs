string word = "successfully";
Dictionary<char, int> dic = new Dictionary<char, int>();
foreach (char item in word)
    {
    dic[item] = 0;
    for (int i = 0; i < word.Length; i++)
    {
        if (item == word[i])
        {
            dic[item] += 1;
        }
    }
}
foreach (var item in dic)
{
    Console.WriteLine($"'{item.Key}' : {item.Value}");
}