using System;
using Client.Protobuf;
using Client.Scripts.Data;
using Client.Scripts.Gameplay;
using Client.Scripts.Tutorials;
using Client.UI.Buttons;
using Client.UI.Tutor;
using Client.UI.Tutorial;
using Client.Windows;
using ClientMigration.Scripts.UI.Elements.Tutorials;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Severex.Tutorials.UI.CanvasElements;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Windows
{
	public class TutorialWindow : GameWindow
	{
		// @formatter:off
		[Header("For Tutorial")]
		[SerializeField] private TutorialProgress  progress;
		[SerializeField] private Button _continueButton;
		[SerializeField] private ClientTutorialFinger _finger;
		[SerializeField] private SubTutorialPopup _subTutorialPopup;
		[SerializeField] private RectTransform _popupContainer;
		
		// @formatter:on

		public Button ContinueButton => _continueButton;
		public RectTransform PopupContainer => _popupContainer;
		public TutorialProgress Progress => progress;

		public Canvas Canvas => _canvas;
		public ClientTutorialFinger Finger => _finger;
		public SubTutorialPopup SubTutorialPopup => _subTutorialPopup;
		
#if RT_DEV && CHEATS
		[Header(("Cheats"))]
		[SerializeField] private Button _cheatButtonCompletedTutorial;

		public Button CheatButtonCompletedTutorial => _cheatButtonCompletedTutorial;

		public void SetCheatButtonCompletedTutorialVisible_Cheat(bool isVisible)
		{
			_cheatButtonCompletedTutorial?.gameObject.SetActive(isVisible);
		}
#endif

		protected override void ScrollToElementIfRequired(GameplayScrollElement scrollElement){}

		public override void Initialize(ThemeLevel level, DefaultLevelData levelData, int countOfLetters,
										FontSize fontSize, bool isWidgetsEnable)
		{
			base.Initialize(level, levelData, countOfLetters, fontSize, isWidgetsEnable);
		}

		protected override UniTask SetScrollState() => UniTask.CompletedTask;

		protected override void Start() { }
	}
}
