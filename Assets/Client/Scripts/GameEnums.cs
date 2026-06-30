namespace Client
{
    public enum Scene
    {
        Initialize,
        Main
    }
    
    public enum TimerFormat
    {
        NONE,
        SS,
        MMSS,
        HHMM,
        HHMMSS,
        DDHHMM
    }

    
    public enum TabsEnum : byte
    {
        Home,
        None = 255
    }

    public enum ErrorReason
    {
        no_connection,
        no_ready_ads,
        purchase_succes,
        subsc_succes,
        purchase_fail,
        subsc_fail,
    }

	public enum MainTimerKeys
	{
		LifeRestore,
		LifeUnlimitedFinished
	}
}