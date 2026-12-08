using Auction.Core;

namespace Auction.AdminPanel;

public class AdminMenu
{
	public static void AddCategory()
	{

		Category[] categories = Data.Categories.GetAll();

		if (categories.Length > 0)
		{
			foreach (Category c in categories)
			{
				Console.WriteLine($"{c.Id}. {c.Name} {(c.ParentId is not null ? $"Parent Id: {c.ParentId}" : "")}");
			}
		}
		else
		{
			Console.WriteLine("No categories exists");
		}

		Console.Write("Enter category name: ");
		string name = Console.ReadLine()!;

		int? parentId = null;

		ConsoleKey key;
		do
		{
			Console.Write("Do you want to add parent category? (y/n): ");
			key = Console.ReadKey(intercept: true).Key;
		}
		while (key != ConsoleKey.Y && key != ConsoleKey.N);

		if (key == ConsoleKey.Y)
		{
			Console.Write("Enter parent id: ");
			parentId = int.Parse(Console.ReadLine()!);
		}

		Data.Categories.AddCategory(name, parentId);
		//Data.Admin.AddCategoryTask(adminId, $"{Admin.Username} | Added category: {name}", int id)
	}
}