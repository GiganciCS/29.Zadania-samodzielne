namespace zadanie1;

class Program
{
    public static string ReverseString(string input)
    {
        char[] charArray = input.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }
    
    static void Main(string[] args)
    {
        string napis = "Hello, World!";
        string reversed = ReverseString(napis);
        Console.WriteLine(reversed);
    }
}
