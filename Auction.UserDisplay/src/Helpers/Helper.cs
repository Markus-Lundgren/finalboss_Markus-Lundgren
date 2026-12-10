using System.Globalization;
using System.Text;

namespace Auction.UserDisplay;

public static class Helper
{
	public static void ReadAndPause(string message)
	{
		Console.WriteLine($"\n{message}");
		Console.WriteLine("===Press any key to continue===");
		Console.ReadKey(intercept: true);
	}

	public static string ValidateStringInput(string message)
	{
		string output = "";
		int top = Console.CursorTop;

		while (true)
		{
			Console.SetCursorPosition(0, top);
			Console.Write(new string(' ', Console.BufferWidth - 1));

			Console.SetCursorPosition(0, top);
			Console.Write(message);

			output = Console.ReadLine()!;
			if (string.IsNullOrWhiteSpace(output))
				continue;
			break;
		}

		Console.SetCursorPosition(0, Console.CursorTop);
		return output;
	}

	public static int ValidateIntInput(string message)
	{
		int output;
		int top = Console.CursorTop;

		do
		{
			Console.SetCursorPosition(0, top);
			Console.Write(new string(' ', Console.BufferWidth - 1));

			Console.SetCursorPosition(0, top);
			Console.Write(message);
		}
		while (!int.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out output));

		Console.SetCursorPosition(0, Console.CursorTop);
		return output;
	}

	public static decimal ValidateDecimalInput(string message)
	{
		decimal output;
		int top = Console.CursorTop;

		do
		{
			Console.SetCursorPosition(0, top);
			Console.Write(new string(' ', Console.BufferWidth - 1));

			Console.SetCursorPosition(0, top);
			Console.Write(message);
		}
		while (!decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out output));

		Console.SetCursorPosition(0, Console.CursorTop);
		return output;
	}

	public static void ExecuteOption(string key, Dictionary<string, IMenuOption> dict)
	{
		dict.TryGetValue(key, out IMenuOption? option);
		if (option is null)
		{
			Console.WriteLine("Something went wrong");
			return;
		}
		option.Execute();
	}

	public static string GetPassword(string message = "Enter password: ")
	{
		Console.Write(message);
		StringBuilder sb = new();
		int cursorLeft = Console.CursorLeft;
		int cursorTop = Console.CursorTop;

		while (true)
		{
			ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

			if (keyInfo.Key == ConsoleKey.Enter)
				break;

			if ((keyInfo.Key == ConsoleKey.Backspace || keyInfo.Key == ConsoleKey.Delete) && sb.Length > 0)
			{
				sb.Remove(sb.Length - 1, 1);
				int currentCol = cursorLeft + sb.Length;
				Console.SetCursorPosition(currentCol, cursorTop);
				Console.Write(' ');
				Console.SetCursorPosition(currentCol, cursorTop);
			}

			if (!char.IsControl(keyInfo.KeyChar))
			{
				sb.Append(keyInfo.KeyChar);
				Console.Write('*');
			}
		}

		return sb.ToString();
	}
}