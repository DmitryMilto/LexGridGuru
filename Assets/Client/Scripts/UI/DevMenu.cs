using Client.DataManger;
using Client.DataManger.AppDataProvider;
using Client.Routing;
using Client.Scripts.Routing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class DevMenu : MonoBehaviour
{
    private static DevMenu _instance;

    [SerializeField] private GameObject _openedPanel;
    [SerializeField] private GameObject _background;

    [SerializeField] private Button _showBtn;
    [SerializeField] private Button _hideBtn;
    [SerializeField] private Button _adsDevMenuButton;
    [SerializeField] private Button _addCoinsButton;
    [SerializeField] private Button _addLifesButton;
    [SerializeField] private Button _increaseCompletedLevelsCountButton;
    [SerializeField] private Button _playLevelButton;
    [SerializeField] private TMP_InputField _levelInputField;

#if RT_DEV
    private AppRouting _appRouting;
    // private CurrenciesDataProvider _currencies;
    private UserDataProvider _user;
    
    [Inject]
    public void Inject(UserDataProvider user, AppRouting appRouting)
    {
        _user = user;
        _appRouting = appRouting;
    }
    
    private void Awake()
    {
        _instance ??= this;
    }

    private void Start()
    {
        _showBtn.onClick.AddListener(Show);
        _hideBtn.onClick.AddListener(Hide);
        // _adsDevMenuButton.onClick.AddListener(AdsDevPanel.Open);
        _addCoinsButton.onClick.AddListener(OnClickAddCoins);
        _addLifesButton.onClick.AddListener(OnClickAddLifes);
        _playLevelButton.onClick.AddListener(OnClickPlayButton);
        _increaseCompletedLevelsCountButton.onClick.AddListener(OnClickIncreaseCompletedLevelsCountButton);
    }

    private void Show()
    {
        _background.SetActive(true);
        _openedPanel.SetActive(true);
        _showBtn.gameObject.SetActive(false);
    }

    private void Hide()
    {
        _background.SetActive(false);
        _openedPanel.SetActive(false);
        _showBtn.gameObject.SetActive(true);
    }
    
    private void OnClickAddCoins()
    {
        // _currencies.Coin.Add(100);
    }
    
    private void OnClickAddLifes()
    {
        // _currencies.Life.Add(1);
    }

    private void OnClickPlayButton()
    {
        if (!int.TryParse(_levelInputField.text, out var levelId)) return;

        _appRouting.Gameplay.StartGame(false);
    }

    private void OnClickIncreaseCompletedLevelsCountButton()
    {
        // _user.CompletedLevelsCount++;
    }
#endif
}