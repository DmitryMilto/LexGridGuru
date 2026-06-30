using System;
using System.Collections.Generic;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
    [Serializable]
    public class PersistTutorial : PersistData
    {
        public string tutorialStep { get; set; }
        public string tutorialSolutionWords { get; set; }
        public string tutorialTableWords { get; set; }
        public string tutorialLevelTitle { get; set; }
        public string tutorialActiveIndex { get; set; }
        public string tutorialActiveId { get; set; }
        public string tutorialActiveSolutionWordIndex { get; set; }
        public string tutorialActiveTableWordIndex { get; set; }
        public string tutorialCorrectIndexList { get; set; }
        public string isTutorialComplete { get; set; }
        public string waitTableSymbol { get; set; }
        public string waitKeyboardSymbol { get; set; }
        public string trackedEventIndex { get; set; }
        public string handPosition { get; set; }
        public string pending { get; set; }
        public string bookTutor { get; set; }
        public string hideCurrentSymbol { get; set; }
        public string locksTutor1Shown { get; set; }
        public string locksTutor2Shown { get; set; }
        public string locksTutor3Shown { get; set; }
        public string locksTutor4Shown { get; set; }
        public string showLocksTutorRepeated { get; set; }
        public string keyboardTutorialShown { get; set; }
        public string checksTutorialShown { get; set; }
        public string mistakesTutorialShown { get; set; }
        public string step1Modal { get; set; }
        public string showStep2Modal { get; set; }
        public string showStep3Modal { get; set; }
        public string showStep4Modal { get; set; }
        public string showStep5Modal { get; set; }
        public string showHintModal { get; set; }
        public string handSymbolId { get; set; }
        public string isScreenOptimazerFeature { get; set; }
        public string tutorialActiveSymbols { get; set; }
        public string helperHintWasShown { get; set; }
        public string errorStreak { get; set; }
        public string hintTutorialShown { get; set; }
        public string _persist { get; set; }

        // Десериализаторы
        [JsonIgnore]
        public int TutorialStep => int.TryParse(tutorialStep, out var v) ? v : 0;

        [JsonIgnore]
        public List<TutorialSolutionWord> TutorialSolutionWords =>
            !string.IsNullOrEmpty(tutorialSolutionWords)
                ? JsonConvert.DeserializeObject<List<TutorialSolutionWord>>(tutorialSolutionWords)
                : null;

        [JsonIgnore]
        public List<TutorialTableWord> TutorialTableWords =>
            !string.IsNullOrEmpty(tutorialTableWords)
                ? JsonConvert.DeserializeObject<List<TutorialTableWord>>(tutorialTableWords)
                : null;

        [JsonIgnore]
        public string TutorialLevelTitle =>
            !string.IsNullOrEmpty(tutorialLevelTitle) && tutorialLevelTitle.StartsWith("\"") && tutorialLevelTitle.EndsWith("\"")
                ? tutorialLevelTitle.Substring(1, tutorialLevelTitle.Length - 2)
                : tutorialLevelTitle;

        [JsonIgnore]
        public int TutorialActiveIndex => int.TryParse(tutorialActiveIndex, out var v) ? v : 0;

        [JsonIgnore]
        public int TutorialActiveId => int.TryParse(tutorialActiveId, out var v) ? v : 0;

        [JsonIgnore]
        public int? TutorialActiveSolutionWordIndex =>
            int.TryParse(tutorialActiveSolutionWordIndex, out var v) ? v : (int?)null;

        [JsonIgnore]
        public int? TutorialActiveTableWordIndex =>
            int.TryParse(tutorialActiveTableWordIndex, out var v) ? v : (int?)null;

        [JsonIgnore]
        public List<int> TutorialCorrectIndexList =>
            !string.IsNullOrEmpty(tutorialCorrectIndexList)
                ? JsonConvert.DeserializeObject<List<int>>(tutorialCorrectIndexList)
                : null;

        [JsonIgnore]
        public bool IsTutorialComplete => bool.TryParse(isTutorialComplete, out var v) && v;

        [JsonIgnore]
        public int? WaitTableSymbol =>
            int.TryParse(waitTableSymbol, out var v) ? v : (int?)null;

        [JsonIgnore]
        public string WaitKeyboardSymbol =>
            !string.IsNullOrEmpty(waitKeyboardSymbol) && waitKeyboardSymbol.StartsWith("\"") && waitKeyboardSymbol.EndsWith("\"")
                ? waitKeyboardSymbol.Substring(1, waitKeyboardSymbol.Length - 2)
                : waitKeyboardSymbol;

        [JsonIgnore]
        public List<int> TrackedEventIndex =>
            !string.IsNullOrEmpty(trackedEventIndex)
                ? JsonConvert.DeserializeObject<List<int>>(trackedEventIndex)
                : null;

        [JsonIgnore]
        public HandPosition HandPosition =>
            !string.IsNullOrEmpty(handPosition)
                ? JsonConvert.DeserializeObject<HandPosition>(handPosition)
                : null;

        [JsonIgnore]
        public bool Pending => bool.TryParse(pending, out var v) && v;

        [JsonIgnore]
        public bool BookTutor => bool.TryParse(bookTutor, out var v) && v;

        [JsonIgnore]
        public bool HideCurrentSymbol => bool.TryParse(hideCurrentSymbol, out var v) && v;

        [JsonIgnore]
        public bool LocksTutor1Shown => bool.TryParse(locksTutor1Shown, out var v) && v;

        [JsonIgnore]
        public bool LocksTutor2Shown => bool.TryParse(locksTutor2Shown, out var v) && v;

        [JsonIgnore]
        public bool LocksTutor3Shown => bool.TryParse(locksTutor3Shown, out var v) && v;

        [JsonIgnore]
        public bool LocksTutor4Shown => bool.TryParse(locksTutor4Shown, out var v) && v;

        [JsonIgnore]
        public bool ShowLocksTutorRepeated => bool.TryParse(showLocksTutorRepeated, out var v) && v;

        [JsonIgnore]
        public bool KeyboardTutorialShown => bool.TryParse(keyboardTutorialShown, out var v) && v;

        [JsonIgnore]
        public bool ChecksTutorialShown => bool.TryParse(checksTutorialShown, out var v) && v;

        [JsonIgnore]
        public bool MistakesTutorialShown => bool.TryParse(mistakesTutorialShown, out var v) && v;

        [JsonIgnore]
        public bool Step1Modal => bool.TryParse(step1Modal, out var v) && v;

        [JsonIgnore]
        public bool ShowStep2Modal => bool.TryParse(showStep2Modal, out var v) && v;

        [JsonIgnore]
        public bool ShowStep3Modal => bool.TryParse(showStep3Modal, out var v) && v;

        [JsonIgnore]
        public bool ShowStep4Modal => bool.TryParse(showStep4Modal, out var v) && v;

        [JsonIgnore]
        public bool ShowStep5Modal => bool.TryParse(showStep5Modal, out var v) && v;

        [JsonIgnore]
        public bool ShowHintModal => bool.TryParse(showHintModal, out var v) && v;

        [JsonIgnore]
        public int? HandSymbolId =>
            int.TryParse(handSymbolId, out var v) ? v : (int?)null;

        [JsonIgnore]
        public bool IsScreenOptimazerFeature => bool.TryParse(isScreenOptimazerFeature, out var v) && v;

        [JsonIgnore]
        public List<int> TutorialActiveSymbols =>
            !string.IsNullOrEmpty(tutorialActiveSymbols)
                ? JsonConvert.DeserializeObject<List<int>>(tutorialActiveSymbols)
                : null;

        [JsonIgnore]
        public bool HelperHintWasShown => bool.TryParse(helperHintWasShown, out var v) && v;

        [JsonIgnore]
        public int? ErrorStreak =>
            int.TryParse(errorStreak, out var v) ? v : (int?)null;

        [JsonIgnore]
        public bool HintTutorialShown => bool.TryParse(hintTutorialShown, out var v) && v;
    }

    [Serializable]
    public class TutorialSolutionWord
    {
        /// <summary>Фраза, связанная со словом</summary>
        public string Phrase { get; set; }

        /// <summary>Список символов слова</summary>
        public List<TutorialSymbol> Data { get; set; }

        /// <summary>Слово разгадано правильно</summary>
        public bool Correct { get; set; }

        /// <summary>Отправлено ли событие</summary>
        public bool EventSending { get; set; }

        /// <summary>Является ли полным словом</summary>
        public bool IsFullWord { get; set; }
    }

    [Serializable]
    public class TutorialTableWord
    {
        /// <summary>Слово разгадано правильно</summary>
        public bool Correct { get; set; }

        /// <summary>Является ли полным словом</summary>
        public bool IsFullWord { get; set; }

        /// <summary>Вопрос к слову</summary>
        public string Question { get; set; }

        /// <summary>Список символов слова</summary>
        public List<TutorialSymbol> Data { get; set; }

        /// <summary>Отправлено ли событие</summary>
        public bool EventSending { get; set; }
    }

    [Serializable]
    public class TutorialSymbol
    {
        /// <summary>Уникальный идентификатор символа</summary>
        public int Id { get; set; }

        /// <summary>Текущее значение символа</summary>
        public string Value { get; set; }

        /// <summary>Правильное значение символа</summary>
        public string Correct { get; set; }

        /// <summary>Позиция символа в слове</summary>
        public int Index { get; set; }
    }

    [Serializable]
    public class HandPosition
    {
        /// <summary>Координата X</summary>
        public float X { get; set; }

        /// <summary>Координата Y</summary>
        public float Y { get; set; }
    }
}