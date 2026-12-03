namespace Auction.AdminPanel;

class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("====Admin panel====");

		while (true)
			AdminMenu.AddCategory();
	}
}
