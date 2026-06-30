using Client.Core;
using DG.Tweening;
using Severex.Core.Coins;
using Severex.Core.Tools.Extensions;
using TMPro;
using UnityEngine;

namespace Client.UI
{
    public class RewardsPanel : MonoBehaviour
    {
        [SerializeField] private RectTransform _rewardRectTransform;
        [SerializeField] private CanvasGroup _rewardCanvasGroup;
        [SerializeField] private RectTransform _rewardCoinsRectTransform;
        [SerializeField] private GameObject _rewardCoins;
        [SerializeField] private TextMeshProUGUI _rewardCoinsText;
        
        public void SetRewards(Reward[] rewards)
        {
            if (rewards == null) return;

            for (var i = 0; i < rewards.Length; i++)
            {
                var reward = rewards[i];
                SetReward(reward.CurrencyType, reward.Count);
            }
        }

        private void SetReward(int currencyType, int count)
        {
            switch (currencyType)
            {
                case CoinCurrencyManager.CurrencyIdConst:
                    _rewardCoins.gameObject.SetActive(true);
                    _rewardCoinsText.gameObject.SetActive(true);
                    _rewardCoinsText.text = string.Format(GameConstants.PlusTemplate, count);
                    break;
            }
        }

        public Tween Show(float offset)
        {
            var sequence = DOTween.Sequence();
            sequence.Join(_rewardCanvasGroup.DOFade(1, 0.3f).From(0));
            sequence.Join(_rewardRectTransform.DOAnchorPosY(0, 0.3f)
                .From(new Vector2(_rewardRectTransform.anchoredPosition.x, offset)));
            return sequence;
        }

        public void ShowFast()
        {
            _rewardCanvasGroup.alpha = 1;
            _rewardRectTransform.SetAnchorPositionY(0);
        }

        public Tween Hide()
        {
            var sequence = DOTween.Sequence();

            sequence.Append(_rewardRectTransform.DOScale(0.74f, 0.4f));
            
            return sequence;
        }
        
        public Sequence RewardsAnimation()
        {
            var sequence = DOTween.Sequence();
            
            if (_rewardCoins.activeSelf)
            {
                sequence.Append(_rewardCoinsRectTransform.DOScale(1.3f, 0.2f));
                sequence.Append(_rewardCoinsRectTransform.DOScale(1f, 0.2f));
            }
            
            return sequence;
        }

        public void ResetView(float offset)
        {
            _rewardRectTransform.SetAnchorPositionY(offset);
            _rewardRectTransform.localScale = Vector3.one;
            _rewardCanvasGroup.alpha = 0;
            
            _rewardCoins.SetActive(false);
            _rewardCoinsText.gameObject.SetActive(false);
        }
    }
}