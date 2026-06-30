using DG.Tweening;
using UnityEngine;

namespace Client.UI.Tutor
{
    public class HandView : MonoBehaviour {
        [SerializeField] private RectTransform _handTap;
        [SerializeField] private CanvasGroup _group;
        private bool _active;
    
        private Tween _handLoopAnimation;
        private Sequence _sequence;
        public void Show(Vector3 worldPos) {
            _active = true;
            /* _group.alpha = 1F;
        transform.position = pivot.position;*/
        
            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.AppendCallback(() =>
            {
                _group.gameObject.SetActive(true);
                _group.transform.position = worldPos;
                //_group.transform.eulerAngles = new Vector3(0, 0, angle);
            
            });

            _sequence.Append(_group.DOFade(1, 0.3f));
            _sequence.Append(AnimationClick());
        }
    
        public void Move(Vector3 worldPos) {
            _handLoopAnimation.SetLoops(0);
            _handLoopAnimation?.Kill(true);
        
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(transform.DOMove(worldPos, 0.4F));
            _sequence.Append(AnimationClick());
            //start click animation
        }

        public void Hide() {
            _active = false;
            _group.alpha = 0F;
            _handLoopAnimation?.Kill();
            _sequence?.Kill();
        }

        private Tween AnimationClick() {
            _sequence = DOTween.Sequence();
            //     _sequence.Append(_tutorialHand.Show(TutorialHand.HandType.Tap, position, angle));
            _sequence.AppendInterval(0.3f);
            _sequence.AppendCallback(() => _handLoopAnimation = ClickAnimation().SetLoops(int.MaxValue));
            return _sequence;
        }
    
        public Tween ClickAnimation()
        {
            var sequence = DOTween.Sequence();
            sequence.Append(_handTap.DOAnchorPos(new Vector2(-15F, 50F), 0.3f));
            sequence.Append(TapDownAnimation());
            sequence.AppendInterval(0.2f);
            sequence.Append(TapUpAnimation());
            sequence.AppendInterval(0.2f);
            sequence.Append(_handTap.DOAnchorPos(Vector3.zero, 0.3f));
            sequence.AppendInterval(0.2f);
            return sequence;
        }
        private Tween TapDownAnimation()
        {
            return _handTap.transform.DOScale(new Vector3(0.9f, 0.9f, 1), 0.3f).From(Vector3.one);
        }
        private Tween TapUpAnimation()
        {
            return _handTap.transform.DOScale(Vector3.one, 0.3f);
        }
    }
}
