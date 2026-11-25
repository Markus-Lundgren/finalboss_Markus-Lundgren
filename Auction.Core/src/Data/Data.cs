namespace Auction.Core;

public static partial class Data
{
	//CRED: Timmy "VonRiddarn" Öhman
	static string GetConnectionPath()
	{
		DirectoryInfo? currentDirectory = new DirectoryInfo(Directory.GetCurrentDirectory());
		while (currentDirectory != null && !File.Exists(Path.Combine(currentDirectory.FullName, "connection.txt")))
			currentDirectory = currentDirectory.Parent;

		if (currentDirectory == null)
			throw new FileNotFoundException("Could not find a .env file in any parent directory.");
		// If we hit it, return the path
		return Path.Combine(currentDirectory.FullName, "connection.txt");
	}
}