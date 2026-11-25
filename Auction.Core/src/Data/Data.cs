namespace Auction.Core;

using System.Data;
using MySql.Data.MySqlClient;
public static partial class Data
{
	static readonly string[] connections = File.ReadAllLines(GetConnectionPath());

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
	private static string GetConnection
	=> $"""
		Server = {connections[0]};
		Port = {connections[1]};
		User = {connections[2]};
		Password = {connections[3]};
		Database = {connections[4]};
	""";

	public static IDbConnection GetDBConnection()
		=> new MySqlConnection(GetConnection);
}