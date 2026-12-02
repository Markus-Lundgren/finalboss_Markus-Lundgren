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
	}
}