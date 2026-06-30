#if !NO_TABS
using System.Linq;
using Severex.Core.Signaling.Base;
using Severex.Core.VContainer;
using Severex.RemoteConfig;
using Severex.Tabs;
using VContainer;

namespace Client.UI.Tabs
{
    public class TabSystem : TabSystem<TabsEnum>, IAutoInjectable
    {
		private LevelCompletedSignalProducer _levelCompletedSignalProducer;
        
        protected override TabsEnum FirstTab => TabsEnum.Home;

        public TabsEnum CurrentTabType => _nowTab?.Tab ?? TabsEnum.None;

        [Inject]
        public void Inject(LevelCompletedSignalProducer levelCompletedSignalProducer)
        {
            _levelCompletedSignalProducer = levelCompletedSignalProducer;
        }

        protected override void Start()
        {
            if (_tabs!= null && _tabs.Count > 0)
            {
                _nowTab = _tabs.First(tab => Equals(tab.Tab, FirstTab));

                for (var i = 0; i < _tabs.Count; i++)
                {
                    if (_tabs[i] == _nowTab)
                    {
                        _nowTab.Activate();
                        _nowTab.PageAnimator?.ShowFast();
                    }
                    else
                    {
                        _tabs[i].Deactivate();
                        _tabs[i].PageAnimator?.HideFast();
                    }

                    _tabs[i].Initialize(this);
                }

                _animationActive = false;

                InitializeTabs();
            }
            
            RemoteConfigManager.OnFetchComplete += OnRemoteConfigFetched;
			
			_levelCompletedSignalProducer.Signal += UpdateLockTabs;
		}

        public void OnClickTab(TabsEnum tabEnumType, bool withRepeat = true)
        {
            var tab = _tabs.FirstOrDefault(tab => tab.Tab == tabEnumType);
            if(tab != null) OnClickTab(tab, withRepeat);
        }
        
        public void UpdateCurrentTab()
        {
            if (_nowTab == null) return;
            
            _nowTab.Activate();
        }

        public void UpdateLockTabs()
        {
            for (var i = 0; i < _tabs.Count; i++)
            {
                if (_tabs[i] is IDissabledTab tab)
                {
                    tab.SetLockTabButton(!tab.IsActive);
                }
            }
        }

        protected override void InitializeTabs()
        {
            base.InitializeTabs();

            UpdateLockTabs();
        }

        protected override void ChangeTab(ATab<TabsEnum> tab, bool withRepeat)
        {
            if (tab is IDissabledTab dissabledTab && !dissabledTab.IsActive)
            {
                dissabledTab.OnDisabledClicked();
                return;
            }
            
            base.ChangeTab(tab, withRepeat);
        }

        private void OnRemoteConfigFetched(bool isFetched)
        {
            if (!isFetched) return;

            UpdateLockTabs();
        }

        public void Dispose()
        {
            for (var i = 0; i < _tabs.Count; i++)
            {
                _tabs[i].Dispose();
            }

			_levelCompletedSignalProducer.Signal -= UpdateLockTabs;
		}
    }
}
#endif