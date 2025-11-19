namespace HelloWorld;

class Program
{
    static void Main(string[] args)
    {
		int sum = 0;
		int number = 999;
		sum = sum + number % 10;
		number = number / 10;
		sum = sum + number % 10;
		number = number / 10;
		sum = sum + number;
		Console.WriteLine(sum);
    }
}
