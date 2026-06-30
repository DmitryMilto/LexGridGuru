using System.Collections;
using System.IO;
using Cysharp.Threading.Tasks;
using Severex.Analytics;
using Severex.Core.DataManager;
using Severex.Core.Tools;
using Severex.Core.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Windows
{
    public class ConfirmEraseWindow : BaseWindowAnimatedPos
    {
        [SerializeField] protected Button _cancelButton;
        [SerializeField] protected Button _deleteButton;

        protected virtual void Start()
        {
            _deleteButton.onClick.AddListener(OnClickDeleteButton);
            _cancelButton.onClick.AddListener(OnClickCancelButton);
        }

        private void OnClickDeleteButton()
        {
            AnalyticsManager.SendResetProgress();
            OnceOnScene.EventSystem.enabled = false;
            ResetProcess().Forget();

            // AdsManager.ShowInterstitial(GameConstants.AdsPlacement.DeleteAccount, (_) => StartCoroutine(ResetProcess()));
        }

		public void EraseAll() => OnClickDeleteButton();

        private void OnClickCancelButton()
        {
            _windowsManager.Replace<SettingsWindow>(this).Initialize();
        }

        private async UniTaskVoid ResetProcess()
        {
            await UniTask.WaitForSeconds(5);

            AnalyticsManager.FogetMe();
            await UniTask.Yield();

			var path =
#if UNITY_EDITOR
				Path.Combine(DM.PersistentPath, DM.MAIN_FOLDER);
#else
				DM.PersistentPath;
#endif
			
            if (Directory.Exists(path))
            {
                string[] filePaths = Directory.GetFiles(path);
                foreach (string filePath in filePaths) File.Delete(filePath);

                string[] directoriesPaths = Directory.GetDirectories(path);
                foreach (string dictionary in directoriesPaths) Directory.Delete(dictionary, true);
                //Directory.Delete(path, true);
            }

            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();

            await UniTask.Yield();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        protected override void OnCloseButtonClicked()
        {
            OnClickCancelButton();
        }
    }
}
