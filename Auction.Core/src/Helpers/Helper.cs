public static class Helper
{
	public static void ReadAndPause(string message)
	{
		Console.WriteLine($"\n{message}");
		Console.WriteLine("===Press any key to continue===");
		Console.ReadKey(intercept: true);
	}
	}
}