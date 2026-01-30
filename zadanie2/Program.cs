namespace zadanie2;

class Program
{
    static void Main(string[] args)
    {
        string slowo1 = "garnek";
        string slowo2 = "czajnik";

        Console.WriteLine($"{slowo1} - {slowo2} | Czy anagramy? {AreAnagrams(slowo1, slowo2)}");

        slowo1 = "listen";
        slowo2 = "silent";

        Console.WriteLine($"{slowo1} - {slowo2} | Czy anagramy? {AreAnagrams(slowo1, slowo2)}");
    }

    static bool AreAnagrams(string str1, string str2)
    {
        if (str1.Length != str2.Length) return false;

        char[] chArr1 = str1.ToCharArray();
        char[] chArr2 = str2.ToCharArray();

        Array.Sort(chArr1);
        Array.Sort(chArr2);

        for(int i = 0 ; i < chArr1.Length; i++)
        {
            if(chArr1[i] != chArr2[i]) return false;
        }

        return true;
    }
}
