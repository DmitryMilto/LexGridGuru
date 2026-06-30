using TMPro;
using UnityEngine;

namespace ClientMigration.Scripts.UI.Elements.Leaderboard
{
	public class NobodyLeaderboardView : MonoBehaviour
	{
		[SerializeField] private TextMeshProUGUI _title;
		
		public TextMeshProUGUI Title => _title;
	}
}
