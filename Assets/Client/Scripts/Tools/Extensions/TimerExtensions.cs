using System;
using Severex.Core.Tools.Extensions;
using Severex.Localizations;

namespace Client.Tools.Extensions
{
    public static class TimerExtensions
    {
        public static string GetFormattedTime(this TimeSpan timeSpan, TimerFormat format)
        {
            switch (format)
            {
                case TimerFormat.SS:
                    return string.Format(GameConstants.Timer.FormatTemplate1, timeSpan.TotalSeconds);
                case TimerFormat.MMSS:
                    return string.Format(GameConstants.Timer.FormatTemplate2, timeSpan.Minutes, timeSpan.Seconds);
                case TimerFormat.HHMM:
                    return string.Format(GameConstants.Timer.FormatTemplate2, timeSpan.Hours, timeSpan.Minutes);
                case TimerFormat.HHMMSS:
                    return string.Format(LockitKey.HMS.Translate(), timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
                case TimerFormat.DDHHMM:
                    return string.Format(GameConstants.Timer.FormatTemplate3, timeSpan.Days, timeSpan.Hours, timeSpan.Minutes);
                default:
                    return timeSpan.ToString();
            }
        }
    }
}