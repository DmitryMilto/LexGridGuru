using System;
using Google.Protobuf.WellKnownTypes;

public partial class LeaderBoardDataProgress
{
	public DateTime LastUpdateLocal
	{
		get => TimestampToLocalWallTime(LastUpdate);
		set => LastUpdate = LocalDateTimeToTimestamp(value);
	}

	private Timestamp LocalDateTimeToTimestamp(DateTime localTime)
	{
		var fakeUtc = DateTime.SpecifyKind(localTime, DateTimeKind.Utc);

		return Timestamp.FromDateTime(fakeUtc);
	}

	private DateTime TimestampToLocalWallTime(Timestamp ts)
	{
		if (ts == null) return DateTime.MinValue;
		var utc = ts.ToDateTime();

		return DateTime.SpecifyKind(utc, DateTimeKind.Local);
	}
}
