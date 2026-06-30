using System;
using Client.DataManger.AppDataProvider;
using Client.Routing;
using Client.Scripts.DataManger.Services;
using Client.UI.Tabs;
using Client.Windows;
using Cysharp.Threading.Tasks;
using Severex.Core.Lives;
using Severex.Core.VContainer;
using Severex.Core.Localizations;
using Severex.Tabs;
using Severex.Core.Tools.Extensions;
using Severex.Core.Windows;
using Severex.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Client.Tabs
{
    public class HomeTab : AClickableTab<TabsEnum>, IAutoInjectable
    {
        public override IPageAnimator PageAnimator => _pageAnimator;

        [Inject] public WindowsManager WindowsManager { get; set; }
        [Inject] public LevelsDataProvider Levels { get; set; }
        [Inject] public UserDataService User { get; set; }
        [Inject] public AppRouting AppRouting { get; set; }
        [Inject] public LivesController LivesController { get; set; }

        [Space]
        [SerializeField] private CanvasGroup _contentCanvasGroup;
        [SerializeField] private AMonoPageAnimator _pageAnimator;
        [SerializeField] private TabButton _tabButton;

        [Header("Bottom Panel:")] 
        [SerializeField] private Button _playButton;
        [SerializeField] private TextMeshProUGUI _playButtonDescriptionTMP;
        [SerializeField] private TextMeshProUGUI _playButtonSubTitle;
        [SerializeField] private GameObject _playButtonImageIcon;
        
        private int _nextLevelNumber;
        private bool _isContentEnded;

        protected void Awake()
        {
            _playButton.onClick.AddListener(OnClickPlayButton);
        }

        public override void SetActiveBadge(bool active)
        {
        }

        protected override void SetActiveView(bool active)
        {
        }

        protected override void SetActiveTab(bool active)
        {
            _tabButton.ActiveTab = active;
            // _nextLevelNumber = _isContentEnded ? Levels.GetNextRandomLevelIndex() : User.CompletedLevelsCount;
            // _isContentEnded = Levels.IsContentEnded();

            if (active)
            {
                UpdateView();
            }
            else
            {
                Dispose();
            }
        }

        private void OnClickPlayButton()
        {
            if (ShowNotEnoughWindow(null, OnClickPlayButton)) return;
            
            OnClickButton().Forget();

            if (_isContentEnded)
            {
                // AppRouting.Gameplay.StartGame(Levels.LevelsList.Levels[_nextLevelNumber].Id,
                //     GameConstants.Analytics.Params.MainScreenKey);
            }
            else
            {
                // AppRouting.Gameplay.StartGame();
            }
        }

        public void UpdateView()
        {
            _contentCanvasGroup.blocksRaycasts = true;
            
            _playButtonDescriptionTMP.text = (_isContentEnded ? LockitKey.CONTINUE_BUT : LockitKey.START_BUT).Translate();
            _playButtonSubTitle.text = string.Format(LockitKey.START_GAME_TEXT.Translate(), _nextLevelNumber + 1);
        }

        private async UniTaskVoid OnClickButton()
        {
            _contentCanvasGroup.blocksRaycasts = false;
            
            await UniTask.WaitForSeconds(1);
            
            _contentCanvasGroup.blocksRaycasts = true;
        }

        private bool ShowNotEnoughWindow(Action onClose, Action onBuySuccess)
        {
            if (!LivesController.IsTimeToShowNotEnough()) return false;

            // WindowsManager.Open<NotEnoughLivesWindow>().Initialize(onClose, onBuySuccess);

            return true;
        }
    }
}