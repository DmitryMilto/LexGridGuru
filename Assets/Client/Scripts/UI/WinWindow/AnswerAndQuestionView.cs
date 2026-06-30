using ClientMigration.Scripts;
using TMPro;
using UnityEngine;

namespace Client.UI.WinWindow
{
    public class AnswerAndQuestionView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _questionText;
        [SerializeField] private TMP_Text _answerText;

        public void Init(string questionText, string answerText)
        {
            _questionText.text = questionText;
            _answerText.text = KeyboardData.ToUpperCase(answerText);
        }
    }
}