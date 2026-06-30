using System.Collections.Generic;

namespace Client.Scripts.Data
{
    public struct QuestionData
    {
        public string Question;
        public WordData WordData;

        public QuestionData(string question, int countOfLettersInAnswer, int wordIndex)
        {
            WordData.WordIndex = wordIndex;
            Question = question;
            WordData.LettersData = new List<LetterData>(countOfLettersInAnswer);
        }
    }
}