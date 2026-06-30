/*using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Client;
using Client.FileManager;
using Client.UI;
#if !NO_ADJUST
using com.adjust.sdk;
#endif
using Firebase.Analytics;
using LunarConsolePlugin;
using Severex;
using Severex.Ads;
using Severex.Ads.DevTools;
using Severex.Localizations;
using Severex.Tools;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Tools
{
    public class DevelopController : MonoBehaviour, IDisposable
    {
        // private AppData _appData;
        // private LivesController _livesController;

        [Inject] private AppData _appData;
        [Inject] private LivesController _livesController;

        [SerializeField] private ImageContainerConfig _imageContainerConfig;

        [SerializeField] private GameObject _mainObject;

        [SerializeField] private Canvas _mainCanvas;
        [SerializeField] private Button _openCloseButton;

        [SerializeField] private LunarConsole _lunarConsole;

        [Header("DevButtons")] [SerializeField]
        private Button _testCrashButton;

        [SerializeField] private Button _testNullRefButton;

        [SerializeField] private Button _adsToolsButton;
        [SerializeField] private Button _saveLogButton;

        [SerializeField] private Button _clearAllDataButton;

        [Header("Gameplay")] [SerializeField] private Button _winLevelButton;
        // [SerializeField] private Button _loseLevelButton;

        [SerializeField] private Button _loadLevelButton;
        [SerializeField] private TMP_InputField _inputFieldLevel;

        [SerializeField] private Button _addLiveButton;
        [SerializeField] private Button _addCrystalsButton;
        [SerializeField] private Button _addUnlimButton;

        [Header("Ads")] [SerializeField] private Button _rewardEnableButton;
        [SerializeField] private ColorSwitcher _rewardEnableButtonSwitcher;
        [SerializeField] private Button _interEnableButton;
        [SerializeField] private ColorSwitcher _interEnableButtonSwitcher;

        [Header("Share")] [SerializeField] private Button _shareAppButton;

        [Header("Language")] [SerializeField] private Button _nextLang;

        private bool _isPanelOpened = false;
        private int neededPriorId = -1;

        private void Awake()
        {
#if !RT_DEV
        _lunarConsole.gameObject.SetActive(false);
        _openCloseButton.gameObject.SetActive(false);
        Destroy(_mainObject);
#else
            _lunarConsole.gameObject.SetActive(true);
            _openCloseButton.gameObject.SetActive(true);
            DontDestroyOnLoad(_mainObject);
#endif
        }

        public void Initialize(AppData appData, LivesController livesController)
        {
            _appData = appData;
            _livesController = livesController;
        }

        private void Start()
        {
            _openCloseButton.onClick.AddListener(OpenClosePanel);
            _adsToolsButton.onClick.AddListener(AdsDevPanel.Open);

            _inputFieldLevel.text = neededPriorId.ToString();

            _rewardEnableButtonSwitcher.SetState(AppData.SkipReward);
            _interEnableButtonSwitcher.SetState(AppData.SkipInter);

            LunarConsole.onConsoleOpened += () =>
            {
                if (AdsManager.IsInternalInitialized) AdsManager.SetBannerActive(false);
            };
            LunarConsole.onConsoleClosed += () =>
            {
                if (AdsManager.IsInternalInitialized) AdsManager.SetBannerActive(true);
            };

            Subscribe();
        }

        public void Dispose()
        {
            _openCloseButton.onClick.RemoveListener(OpenClosePanel);
            _adsToolsButton.onClick.RemoveListener(AdsDevPanel.Open);

            UnSubcribe();
        }

        private void OpenClosePanel()
        {
            _isPanelOpened = !_isPanelOpened;

            _mainCanvas.enabled = _isPanelOpened;
        }

        //

        private void Subscribe()
        {
            _testCrashButton.onClick.AddListener(TestCrash);
            _testNullRefButton.onClick.AddListener(TestNullRef);

            _saveLogButton.onClick.AddListener(SaveLog);

            _clearAllDataButton.onClick.AddListener(ClearAllData);

            _winLevelButton.onClick.AddListener(CompleteLevel);
            // _loseLevelButton.onClick.AddListener(NextLevel);

            _addLiveButton.onClick.AddListener(AddLive);
            _addCrystalsButton.onClick.AddListener(AddCrystals);
            _addUnlimButton.onClick.AddListener(AddUnlim);

            _loadLevelButton.onClick.AddListener(StartPrioIdLevel);
            _inputFieldLevel.onValueChanged.AddListener(SetNewLevelId);

            _rewardEnableButton.onClick.AddListener(() =>
            {
                _rewardEnableButtonSwitcher.SetState(!AppData.SkipReward);
                AppData.SkipReward = !AppData.SkipReward;
            });
            _interEnableButton.onClick.AddListener(() =>
            {
                _interEnableButtonSwitcher.SetState(!AppData.SkipInter);
                AppData.SkipInter = !AppData.SkipInter;
            });

            _shareAppButton.onClick.AddListener(SendAppShare);

            _nextLang.onClick.AddListener(ChangeToNextLanguage);
        }

        private void UnSubcribe()
        {
            _testCrashButton.onClick.RemoveListener(TestCrash);
            _testNullRefButton.onClick.RemoveListener(TestNullRef);

            _saveLogButton.onClick.RemoveListener(SaveLog);

            _clearAllDataButton.onClick.RemoveListener(ClearAllData);

            _winLevelButton.onClick.RemoveListener(CompleteLevel);
            // _loseLevelButton.onClick.RemoveListener(NextLevel);

            _addLiveButton.onClick.RemoveListener(AddLive);
            _addCrystalsButton.onClick.RemoveListener(AddCrystals);
            _addUnlimButton.onClick.RemoveListener(AddUnlim);

            _loadLevelButton.onClick.AddListener(StartPrioIdLevel);
            _inputFieldLevel.onValueChanged.RemoveListener(SetNewLevelId);

            _rewardEnableButton.onClick.RemoveAllListeners();
            _interEnableButton.onClick.RemoveAllListeners();

            _shareAppButton.onClick.RemoveListener(SendAppShare);

            _nextLang.onClick.RemoveListener(ChangeToNextLanguage);
        }

        private void SaveLog()
        {
            // LogSaver.SaveLog();
        }

        private void TestCrash()
        {
            UnityEngine.Diagnostics.Utils.ForceCrash(UnityEngine.Diagnostics.ForcedCrashCategory.AccessViolation);
            throw new System.Exception($"[{this}] Test exception, please ignore");
        }

        private void TestNullRef()
        {
            DDebug.LogException(
                new Exception(
                    $"[{this}] Was invoke test nullref. Try find nullRef in method TestNullRef, please ignore"));
            GameObject go = null;
            go.transform.position = new Vector3();
        }

        private void ShowMediationDebugger()
        {
            MaxSdk.ShowMediationDebugger();
        }

        //

        private void ClearAllData()
        {
            IEnumerator RemoveProcess()
            {
                yield return null;

                //Place to send request to backend
#if !NO_FIREBASE
                FirebaseAnalytics.ResetAnalyticsData();
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(false);
#endif

#if !NO_ADJUST && (UNITY_IOS || UNITY_ANDROID) && !RT_DEV
            Adjust.gdprForgetMe();
#endif

                yield return null;
                if (Directory.Exists(Application.persistentDataPath))
                {
                    string[] filePaths = Directory.GetFiles(Application.persistentDataPath);
                    foreach (string filePath in filePaths) File.Delete(filePath);

                    string[] directoriesPaths = Directory.GetDirectories(Application.persistentDataPath);
                    foreach (string dictionary in directoriesPaths) Directory.Delete(dictionary, true);
                }

                //local
                var savePath = _appData.SavesPath;
                if (Directory.Exists(savePath))
                {
                    string[] filePaths = Directory.GetFiles(savePath);
                    foreach (string filePath in filePaths) File.Delete(filePath);

                    string[] directoriesPaths = Directory.GetDirectories(savePath);
                    foreach (string dictionary in directoriesPaths) Directory.Delete(dictionary, true);
                }

                PlayerPrefs.DeleteAll();
                PlayerPrefs.Save();

                yield return null;

                Application.Quit();
            }

            CoroutineManager.StartCoroutineStatic(RemoveProcess());
        }

        private void CompleteLevel()
        {
            DDebug.Log(
                $"[{this}] Complete level - {AppData.GetPlayerLevel(AppData.CurrentLanguage)} {AppData.CurrentLanguage} {AppData.LevelsServerGroup}");
            GameManager.CompleteGame();
        }

        private void AddLive()
        {
            _livesController.Add(1);
        }

        private void AddCrystals()
        {
            _appData.AddCurrency(CurrencyType.Crystals, 50);
        }

        private void AddUnlim()
        {
            _livesController.ActivateUnlimited(1, false);
            _appData.GetCurrencyPrefs(CurrencyType.Life).UpdateVisible();
        }

        private void SetNewLevelId(string value)
        {
            try
            {
                var newValue = int.Parse(value);

                if (newValue >= 0)
                {
                    neededPriorId = newValue;
                    Debug.Log($"[{this}] Current prior change to {neededPriorId}");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[{this}] " + e);
            }
        }

        private void StartPrioIdLevel()
        {
            if (neededPriorId != -1)
            {
                AppData.SetLoopedLevel(neededPriorId, AppData.CurrentLanguage);
                AppData.SetPlayerLevel(neededPriorId, AppData.CurrentLanguage);
                _appData.ClearLoadedLevelsAndMapping();
                GameManager.StartGameId(neededPriorId, true);

                DDebug.Log($"[{this}] Try start level prio - {neededPriorId}");

                neededPriorId = -1;
                _inputFieldLevel.text = neededPriorId.ToString();
            }
        }

        private void SendAppShare()
        {
            NativeShareManager.SendNativeShareMessage("subject", "text",
                $"market://details?id={Application.identifier}", texture: _imageContainerConfig.AppIconIos);
        }

        private void ChangeToNextLanguage()
        {
            var oldLanguage = AppData.CurrentLanguage;
            var currentLangIndex = AppData.SupportLanguages.IndexOf(oldLanguage);
            var newLang = (SystemLanguage)(currentLangIndex + 1 < AppData.SupportLanguages.Count
                ? AppData.SupportLanguages[currentLangIndex + 1]
                : AppData.SupportLanguages[0]);
            AppData.CurrentLanguage = newLang;

            GameManager.ResetProgress();

            _appData.ReInitialize((serverStatus) =>
            {
                DDebug.Log($"[{this}] Change languge - load level with status - {serverStatus}");
            });
        }
    }
}
*/