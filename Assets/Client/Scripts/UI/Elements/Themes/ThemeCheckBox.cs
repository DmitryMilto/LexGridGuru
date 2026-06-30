using System.Threading;
using Client;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ClientMigration.Scripts.UI.Elements.Themes
{
    public class ThemeCheckBox : MonoBehaviour
    {
		[SerializeField] private Image _background;
        [SerializeField] private GameObject _completedObject;
        [SerializeField] private GameObject _playObject;
        [SerializeField] private GameObject _lockedObject;

        public void EnableCompleted()
		{
			_background.color = GameConstants.Colors.BLUE_COLOR;
			SetActiveStates(true, false, false);
		}

		public void EnableLocked()
		{
			_background.color = Color.white;
			SetActiveStates(false, true, false);
		}

		public void EnablePlay()
		{
			_background.color = GameConstants.Colors.DEFAULT_GRAY_COLOR;
			SetActiveStates(false, false, true);
		}

		public async UniTask AnimateShowCompletedAsync(CancellationToken token)
        {
            var sequence = DOTween.Sequence();

            var tween1 = transform.DOScale(Vector3.one * 1.1f, 0.25f)
                .SetEase(Ease.OutBack);
            var tween2 = transform.DOScale(Vector3.one, 0.25f);

            sequence.Append(tween1).Append(tween2);

            await sequence.Play().ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, token);
        }

        private void SetActiveStates(bool completed, bool locked, bool play)
        {
            _completedObject.SetActive(completed);
            _lockedObject.SetActive(locked);
            _playObject.SetActive(play);
        }
    }
}