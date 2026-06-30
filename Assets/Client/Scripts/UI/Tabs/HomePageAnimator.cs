using DG.Tweening;
using Severex.Tabs;
using UnityEngine;

namespace Blocks.Core.Tabs
{
    public class HomePageAnimator : AMonoPageAnimator
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private RectTransform _leftBorderGroupRectTransform;
        [SerializeField] private RectTransform _rightBorderGroupRectTransform;
        
        public override void HideFast()
        {
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.alpha = 0;
            // gameObject.SetActive(false);
        }

        public override void ShowFast()
        {
            // gameObject.SetActive(true);
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.alpha = 1;
        }

        public override Tween Hide()
        {
            _canvasGroup.blocksRaycasts = false;
            return DOTween.Sequence()
                .Append(_canvasGroup.DOFade(0, 0.2f))
                
                .Join(_leftBorderGroupRectTransform.DOAnchorPosX(-_leftBorderGroupRectTransform.rect.width - 64f, 0.2f))
                .Join(_rightBorderGroupRectTransform.DOAnchorPosX(_rightBorderGroupRectTransform.rect.width + 64f, 0.2f));
            // .AppendCallback(() => gameObject.SetActive(false));
        }

        public override Tween Show()
        {
            // prepare // todo change to needed place
            _leftBorderGroupRectTransform.anchoredPosition = new Vector2(-_leftBorderGroupRectTransform.rect.width - 64f, _leftBorderGroupRectTransform.anchoredPosition.y);
            _rightBorderGroupRectTransform.anchoredPosition = new Vector2(_rightBorderGroupRectTransform.rect.width + 64f, _rightBorderGroupRectTransform.anchoredPosition.y);
            
            // gameObject.SetActive(true);
            return DOTween.Sequence()
                .Append(_canvasGroup.DOFade(1, 0.2f))
                .AppendCallback(() => _canvasGroup.blocksRaycasts = true)
                
                .Append(_leftBorderGroupRectTransform.DOAnchorPosX(0, 0.2f))
                .Join(_rightBorderGroupRectTransform.DOAnchorPosX(0, 0.2f));
        }

        public override void Prepare()
        {
            // prepare // todo change to needed place
            _leftBorderGroupRectTransform.anchoredPosition = new Vector2(-_leftBorderGroupRectTransform.rect.width - 64f, _leftBorderGroupRectTransform.anchoredPosition.y);
            _rightBorderGroupRectTransform.anchoredPosition = new Vector2(_rightBorderGroupRectTransform.rect.width + 64f, _rightBorderGroupRectTransform.anchoredPosition.y);
            
            gameObject.SetActive(true);
        }
    }
}