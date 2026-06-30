using System;
using System.Collections.Generic;

namespace Client.Scripts.React.Data.Progress
{
    /// <summary>
    ///     Данные о слове таблицы уровня.
    /// </summary>
    [Serializable]
    public class LevelTableWord
    {
        /// <summary>Вопрос.</summary>
        public string Question { get; set; }

        /// <summary>Слово.</summary>
        public string Word { get; set; }

        /// <summary>Правильное ли слово.</summary>
        public bool Correct { get; set; }

        /// <summary>Данные символов (устаревший тип).</summary>
        public List<LevelSymbolData> Data { get; set; }

        /// <summary>Список идентификаторов символов.</summary>
        public List<string> SymbolsList { get; set; }

        /// <summary>Полное ли слово.</summary>
        public bool IsFullWord { get; set; }

        /// <summary>Маска (опционально).</summary>
        public string Mask { get; set; }

        /// <summary>Скрыть ли вопрос в бандле (опционально).</summary>
        public bool? BundleQuestionHide { get; set; }

        /// <summary>Отправка события (опционально).</summary>
        public bool? EventSending { get; set; }
    }
}