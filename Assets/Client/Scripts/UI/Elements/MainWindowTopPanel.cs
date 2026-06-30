using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements
{
    public class MainWindowTopPanel : ATopPanel
    {
        [SerializeField] private Button _noAdsButton;
        [SerializeField] private Button _leaderboardsButton;
        [SerializeField] private Button _statisticsButton;
        
        public Button NoAdsButton => _noAdsButton;
        public Button LeaderboardsButton => _leaderboardsButton;
        public Button StatisticsButton => _statisticsButton;
        
    }
}