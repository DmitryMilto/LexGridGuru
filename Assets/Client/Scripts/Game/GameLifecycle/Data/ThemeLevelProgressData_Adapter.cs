using Severex.Core.GameLifecycle.Gameplay.Data;

public partial class ThemeLevelProgressData : ILevelProgressData
{
	public bool HasProgress => CompletedLettersIndexes?.Count > 0 || FilledLetters.Count > 0;
	public bool IsInProgress { get; set; }
	public bool IsFirstStart { get; set; }

	public int TryCount
	{
		get => CountOfLevelRestarts;
		set { }
	}

	public bool IsCompleted { get; }
}
