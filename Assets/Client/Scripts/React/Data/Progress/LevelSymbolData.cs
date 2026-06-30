using System;
using Client.Scripts.React.Enums;

namespace Client.Scripts.React.Data.Progress
{
    /// <summary>
    ///     Данные о символе уровня.
    /// </summary>
    [Serializable]
    public class LevelSymbolData
    {
        /// <summary>Идентификатор символа.</summary>
        public string Id { get; set; }

        /// <summary>Значение символа.</summary>
        public string Value { get; set; }

        /// <summary>Правильное значение символа.</summary>
        public string Correct { get; set; }

        /// <summary>Индекс символа.</summary>
        public int Index { get; set; }

        /// <summary>Является ли активным символом.</summary>
        public bool IsActiveSymbol { get; set; }

        /// <summary>Является ли индекс активным.</summary>
        public bool IsActiveSymbolIndex { get; set; }

        /// <summary>Правильное ли состояние символа.</summary>
        public bool IsCorrectState { get; set; }

        /// <summary>Применена ли подсказка.</summary>
        public bool IsHintApplied { get; set; }

        /// <summary>Тип символа.</summary>
        public LevelSymbolType SymbolType { get; set; }

        /// <summary>Статус блокировки символа.</summary>
        public LockedSymbolStatus LockedStatus { get; set; }

        /// <summary>Первый ли символ в слове.</summary>
        public bool IsFirstInWord { get; set; }

        /// <summary>Последний ли символ в слове.</summary>
        public bool IsLastInWord { get; set; }
    }
}