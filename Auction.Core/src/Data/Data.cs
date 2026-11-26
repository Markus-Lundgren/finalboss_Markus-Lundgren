namespace Auction.Core;

using System.Data;
using MySql.Data.MySqlClient;
public static partial class Data
{
	static readonly string[] connections = File.ReadAllLines(GetFilepath("connection.txt"));

	//CRED: Timmy "VonRiddarn" Öhman, rework by me
	static string GetFilepath(string filename)
	{
		DirectoryInfo? currentDirectory = new DirectoryInfo(Directory.GetCurrentDirectory());
		while (currentDirectory != null && !File.Exists(Path.Combine(currentDirectory.FullName, filename)))
			currentDirectory = currentDirectory.Parent;

		if (currentDirectory == null)
			throw new FileNotFoundException($"Could not find the file: \"{filename}\" in any parent directory.");

		return Path.Combine(currentDirectory.FullName, filename);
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