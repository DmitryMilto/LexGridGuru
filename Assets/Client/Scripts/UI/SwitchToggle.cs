using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    [RequireComponent(typeof(Toggle))]
    public class SwitchToggle : MonoBehaviour
    {
        [SerializeField] private Animator switchAnimator = null;
        [SerializeField] private Toggle _toggle = null;
        public Toggle Toggle => _toggle;
        bool active;
        bool initialized = false;

        private void Awake()
        {
            if (_toggle == null)
                _toggle = GetComponent<Toggle>();

            _toggle.onValueChanged.AddListener(OnToggle);
        }

        private void OnDestroy()
        {
            if (_toggle != null)
                _toggle.onValueChanged.RemoveListener(OnToggle);
        }

        public void OnToggle(bool value)
        {
            this.active = value;


            this.switchAnimator.SetBool("switch-" + (value ? "on" : "off"), true);

            this.initialized = true;
        }

        void OnEnable()
        {
            if (this.initialized)
            {
                this.switchAnimator.Play("switch-" + (this.active ? "on" : "off"));
            }
        }
    }
}
