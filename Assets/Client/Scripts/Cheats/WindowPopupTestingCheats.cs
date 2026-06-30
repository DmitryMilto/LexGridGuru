#if CHEATS
using Client.Scripts.DataManger.Services;
using Client.Scripts.Game;
using Client.Scripts.Game.Loadings;
using Client.Scripts.Services;
using Client.Scripts.Windows.Popovers;
using Client.Scripts.Windows.Splashes;
using Client.Windows;
using JetBrains.Annotations;
using Severex.Cheats;
using Severex.Core.Localizations;
using Severex.Core.Windows;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class WindowPopupTestingCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly WindowsManager _windowsManager;
		private readonly SpecialOfferService _specialOfferService;
		private readonly NotEnoughLivesWindowOpenService _notEnoughLivesWindowOpenService;

		private const string NAME_TAB = "Windows/Popups";

		public WindowPopupTestingCheats(CheatsWindowController cheatsWindowController,
										WindowsManager windowsManager,
										SpecialOfferService specialOfferService,
										NotEnoughLivesWindowOpenService notEnoughLivesWindowOpenService)
		{
			_cheatsWindowController = cheatsWindowController;
			_windowsManager = windowsManager;
			_specialOfferService = specialOfferService;
			_notEnoughLivesWindowOpenService = notEnoughLivesWindowOpenService;
		}

		public void Build()
		{
			InitWindows();
			InitPopups();
			InitSplashes();
		}

		private void InitWindows()
		{
			const string header = "Windows";
			var section = _cheatsWindowController.GetSection(header, NAME_TAB);
		}

		private void InitPopups()
		{
			const string header = "Popups";
			var section = _cheatsWindowController.GetSection(header, NAME_TAB);

			void LoadingLevelPopup()
			{
				var popup = _windowsManager.GetWindow<LoadingLevelPopup>();
				_windowsManager.Open(popup);
			}

			section.AddButton("Loading Level", LoadingLevelPopup, closeAfterClick: true);
			section.AddLineBreaker();

			void ShowNoInternetPopup()
			{
				var popup = _windowsManager.GetWindow<NoInternetConnectionWindow>();
				_windowsManager.Open(popup);
			}

			void ShowOutOfMistakesPopup()
			{
				var popup = _windowsManager.GetWindow<MistakesLimitPopover>();
				popup.Initialize(() => { popup.Close(); }, () => { popup.Close(); }, () => { popup.Close(); });
				_windowsManager.Open(popup);
			}

			void ShowNoVideoPopup()
			{
				var popup = _windowsManager.GetWindow<NoVideoAvailableWindow>();
				_windowsManager.Open(popup);
			}

			void ShowNativeWindowLoadingPopup()
			{
				var popup = _windowsManager.GetWindow<NativeWindowLoadingPopup>();
				_windowsManager.Open(popup);
			}

			void ShowSpecialOfferPopup()
			{
				_specialOfferService.OpenSpecialOffer(new SpecialOfferService.SpecialOfferAnalyticsData());
			}

			void ShowOutOfLivesPopup()
			{
				_notEnoughLivesWindowOpenService.OpenNotEnoughLivesWindow("cheats");
			}

			section.AddButton("No Internet Connection", ShowNoInternetPopup, closeAfterClick: true);
			section.AddButton("Out of Mistakes", ShowOutOfMistakesPopup, closeAfterClick: true);
			section.AddButton("Out of Lives", ShowOutOfLivesPopup, closeAfterClick: true);
			section.AddButton("No Video", ShowNoVideoPopup, closeAfterClick: true);
			section.AddButton("Native Window Loading", ShowNativeWindowLoadingPopup, closeAfterClick: true);
			section.AddButton("Special Offer", ShowSpecialOfferPopup, closeAfterClick: true);

			section.AddLineBreaker();

			void ShowNewLanguagePopup()
			{
				var popup = _windowsManager.GetWindow<NewLanguagePopover>();
				popup.Initialize(SystemLanguageSeverex.Spanish);
				_windowsManager.Open(popup);
			}

			section.AddButton("New Language", ShowNewLanguagePopup, closeAfterClick: true);
			
			void ShowPopupWithoutBanner()
			{
				var popup = _windowsManager.GetWindow<PopoverWithoutBanner>();
				_windowsManager.ReplaceCurrent(popup);
			}
			
			section.AddButton("Popup Without Banner", ShowPopupWithoutBanner, closeAfterClick: true);
		}

		private void InitSplashes()
		{
			const string header = "Splashes";
			var section = _cheatsWindowController.GetSection(header, NAME_TAB);

			void OpenFreeGift()
			{
				var popup = _windowsManager.GetWindow<GiveShopsGiftSplash>();
				popup.Initialize(1);
				_windowsManager.Open(popup);
			}

			section.AddButton("Free gift", OpenFreeGift, closeAfterClick: true);
		}
	}
}
#endif
