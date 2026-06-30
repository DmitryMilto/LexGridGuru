using Client.UI;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Tabs
{
    public class TabButton : Button
    {
        [SerializeField] private TextMeshProUGUI _buttonTitle;
        [SerializeField] private Graphic _icon;
        [SerializeField] private AButtonBadge _badge;

        [SerializeField] private Color _normalTextColor;
        [SerializeField] private Color _highlightedTextColor;
        [SerializeField] private Color _pressedTextColor;
        [SerializeField] private Color _disabledTextColor;

        [SerializeField] private Color _normalIconColor;
        [SerializeField] private Color _highlightedIconColor;
        [SerializeField] private Color _pressedIconColor;
        [SerializeField] private Color _disabledIconColor;

        [Header("Additional")] 
        [SerializeField] private Image _enableImage;
        [SerializeField] private Image _iconImage;
        [SerializeField] private ChangeResourcesViewElements<Button.SelectionState, Sprite> _iconAssetsPack;
        
        private bool _activeTab = false;
        private bool _lockTab = false;

        public bool ActiveTab
        {
            get { return _activeTab; }
            set
            {
                _activeTab = value;
                UpdateState();
            }
        }
        
        public bool LockTab
        {
            get { return _lockTab; }
            set
            {
                _lockTab = value;
                UpdateState();
            }
        }

        public void UpdateState()
        {
            if (LockTab)
            {
                interactable = false;
                DoStateTransition(SelectionState.Disabled, true);
                return;
            }
            else
            {
                interactable = true;
            }
            
            if (ActiveTab)
            {
                DoStateTransition(SelectionState.Highlighted, true);
                _badge?.DisableBadge();
            }
            else
                DoStateTransition(SelectionState.Normal, true);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (state == SelectionState.Disabled)
            {
                base.DoStateTransition(state, instant);

                UpdateColors(state);
                return;
            }
            
            if (state != SelectionState.Pressed)
            {
                if (ActiveTab)
                    state = SelectionState.Highlighted;
                else
                    state = SelectionState.Normal;
            }

            base.DoStateTransition(state, instant);

            UpdateColors(state);
        }
        
        public void UpdateColors()
        {
            if (ActiveTab)
                UpdateColors(SelectionState.Highlighted);
            else
                UpdateColors(SelectionState.Normal);
        }

        private void UpdateColors(SelectionState state)
        {
            var color = _buttonTitle.color;
            var iconColor = _icon?.color ?? Color.clear;
            switch (state)
            {
                case SelectionState.Highlighted:
                    color = _highlightedTextColor;
                    iconColor = _highlightedIconColor;
                    break;
                case SelectionState.Pressed:
                    color = _pressedTextColor;
                    iconColor = _pressedIconColor;
                    break;
                case SelectionState.Normal:
                    color = _normalTextColor;
                    iconColor = _normalIconColor;
                    break;
                case SelectionState.Disabled:
                    color = _disabledTextColor;
                    iconColor = _disabledIconColor;
                    break;
            }

            _buttonTitle.color = color;
            if (_icon != null)
            {
                _icon.color = iconColor;
            }

            if(_enableImage != null) 
                // _iconImage.sprite = _iconAssetsPack.ReturnResource(state, SelectionState.Normal);
                _enableImage.gameObject.SetActive(state == SelectionState.Highlighted || state == SelectionState.Pressed);
        }
    }
}