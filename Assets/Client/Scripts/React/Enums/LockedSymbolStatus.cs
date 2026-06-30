namespace Client.Scripts.React.Enums
{
    /// <summary>
    ///     Статус блокировки символа.
    /// </summary>
    public enum LockedSymbolStatus
    {
        /// <summary>Заблокирован.</summary>
        Locked,

        /// <summary>Разблокирован.</summary>
        Unlocked,

        /// <summary>Частично заблокирован слева.</summary>
        PartialLeft,

        /// <summary>Частично заблокирован справа.</summary>
        PartialRight
    }
}