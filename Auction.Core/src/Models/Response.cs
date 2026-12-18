namespace Auction.Core;

public readonly struct Response(int code, bool hasSucceeded, string? message)
{
	public readonly int Code = code;
	public readonly bool HasSucceeded = hasSucceeded;
	public readonly string Message = message ?? "";
}