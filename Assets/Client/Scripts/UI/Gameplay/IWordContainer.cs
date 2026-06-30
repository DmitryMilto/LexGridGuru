using System;
using System.Threading;
using Client.Scripts.Data;
using Cysharp.Threading.Tasks;

namespace Client.Scripts.Gameplay
{
	public interface IWordContainer
	{
		event Action<WordLetterView> OnLetterSelected;
		event Action<IWordContainer> OnWordFilled;

		WordView WordView { get; }
		UniTask AnimateWordFilledAsync();

		void EnableRedHighlight();
		void Highlight();
		void UnHighlight();
		public void ResetProgress(WordData wordData);
	}
}
