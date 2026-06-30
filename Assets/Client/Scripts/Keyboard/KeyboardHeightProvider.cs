#if !UNITY_EDITOR
using UnityEngine;
#endif

namespace Client.Scripts.Keyboard
{
    public static class KeyboardHeightProvider
    {
        private static IKeyboardHeightProvider _instance;

        public static IKeyboardHeightProvider GetProvider()
        {
            if (_instance == null)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                _instance = new AndroidKeyboardHeightProvider();
#elif UNITY_IOS && !UNITY_EDITOR
                _instance = new IOSKeyboardHeightProvider();
#else
                _instance = new EditorKeyboardHeightProvider();
#endif
            }
            return _instance;
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    public class AndroidKeyboardHeightProvider : IKeyboardHeightProvider
    {
        private static AndroidJavaClass _keyboardHelper;

        public AndroidKeyboardHeightProvider()
        {
            if (_keyboardHelper == null)
            {
                _keyboardHelper = new AndroidJavaClass("com.severex.word.crossword.logic.puzzles.keyboard.KeyboardHelper");
            }
        }

        public int GetKeyboardHeight()
        {
            if (_keyboardHelper == null)
            {
                _keyboardHelper = new AndroidJavaClass("com.severex.word.crossword.logic.puzzles.keyboard.KeyboardHelper");
            }

            return _keyboardHelper.CallStatic<int>("getKeyboardHeight");
        }
    }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    public class IOSKeyboardHeightProvider : IKeyboardHeightProvider
    {
		public int GetKeyboardHeight()
        {
            // Unity-only: relies on TouchScreenKeyboard area on iOS
            if (!TouchScreenKeyboard.visible)
                return 0;

            var area = TouchScreenKeyboard.area;
            var height = area.height;
            if (height <= 0f)
                return 0;

            return Mathf.RoundToInt(height);
        }
    }
#endif

#if UNITY_EDITOR
    public class EditorKeyboardHeightProvider : IKeyboardHeightProvider
    {
        public int GetKeyboardHeight() => 0;
    }
#endif
}
