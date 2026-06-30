using System;
using System.Globalization;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
    [Serializable]
    public class PersistApp : PersistData
	{
		[JsonProperty("installAppVersion")]
		private string _installAppVersion; // с какой версии юзер начал играть
		
		[JsonIgnore]
		public string InstallAppVersion
		{
			get => _installAppVersion.Unwrap();
			set => _installAppVersion = value.ToReactString();
		}

		[JsonProperty("appVersion")]
		private string _appVersion;
		
		[JsonIgnore]
		public string AppVersion
		{
			get => _appVersion.Unwrap();
			set => _appVersion = value.ToReactString();
		}

		[JsonProperty("sessionCounter")]
		public int SessionCounter { get; set; }
		
		[JsonProperty("installDate")]
		private string _installDate;
		
		[JsonIgnore]
		public string InstallDate
		{
			get => _installDate.Unwrap();
			set => _installDate = value.ToReactString();
		}

		[JsonProperty("vibration")]
		public bool Vibration { get; set; }

		[JsonProperty("sound")]
		public bool Sound { get; set; }

		[JsonProperty("prevSoundName")]
		private string _prevSoundName;
		
		[JsonIgnore]
		public string PrevSoundName
		{
			get => _prevSoundName.Unwrap();
			set => _prevSoundName = value.ToReactString();
		}

		[JsonProperty("hints")]
		private string _hints;
		
		[JsonIgnore]
		public int Hints
		{
			get => int.TryParse(_hints, out var result) ? result : 0;
			set => _hints = value.ToString();
		}

		[JsonProperty("fiftyFifty")]
		private string _fiftyFifty;

		[JsonIgnore]
		public int FiftyFifty
		{
			get => int.TryParse(_fiftyFifty, out var result) ? result : 0;
			set => _fiftyFifty = value.ToString();
		}

		[JsonProperty("totalLevels")]
		public string TotalLevels { get; set; }

		[JsonProperty("sessionDate")]
		private string _sessionDate;
		
		[JsonIgnore]
		public string SessionDate
		{
			get => _sessionDate.Unwrap();
			set => _sessionDate = value.ToReactString();
		}

		[JsonProperty("nextFreeHintTime")]
		private string _nextFreeHintTime { get; set; }

		[JsonIgnore]
		public long NextFreeHintTimeUnix
		{
			get
			{
				var raw = _nextFreeHintTime.Unwrap();
				
				if (DateTime.TryParse(
					    raw,
					    CultureInfo.InvariantCulture,
					    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
					    out var dateTime))
				{
					return new DateTimeOffset(dateTime).ToUnixTimeSeconds();
				}

				return 0L;
			}
			set => _nextFreeHintTime = value.ToString(CultureInfo.InvariantCulture);
		}

		[JsonProperty("freeHintAvailable")]
		public bool FreeHintAvailable { get; set; }

		[JsonProperty("freeHintAnimation")]
		public bool FreeHintAnimation { get; set; }

		[JsonProperty("testGroupName")]
		public string TestGroupName { get; set; }

		[JsonProperty("gameModeExceptDaily")]
		public string GameModeExceptDaily { get; set; }

		[JsonProperty("customLanguage")]
		private string _customLanguage { get; set; }

		[JsonIgnore]
		public string CustomLanguage
		{
			get => _customLanguage.Unwrap();
			set => _customLanguage = value.ToReactString();
		}

		[JsonProperty("languageToOffer")]
		public string LanguageToOffer { get; set; }

		[JsonProperty("langPtOffered")]
		public bool LangPtOffered { get; set; }

		[JsonProperty("langEsOffered")]
		public bool LangEsOffered { get; set; }

		[JsonProperty("langFrOffered")]
		public bool LangFrOffered { get; set; }

		[JsonProperty("langRuOffered")]
		public bool LangRuOffered { get; set; }

		[JsonProperty("langTrOffered")]
		public bool LangTrOffered { get; set; }

		[JsonProperty("langItOffered")]
		public bool LangItOffered { get; set; }

		[JsonProperty("langDeOffered")]
		public bool LangDeOffered { get; set; }

		[JsonProperty("langPlOffered")]
		public bool LangPlOffered { get; set; }

		[JsonProperty("langMsOffered")]
		public bool LangMsOffered { get; set; }
		
		[JsonProperty("langIdOffered")]
		public bool LangIdOffered { get; set; }
		
		[JsonProperty("langSvOffered")]
		public bool LangSvOffered { get; set; }

		[JsonProperty("initLevelsLang")]
		private string _initLevelsLang;

		[JsonIgnore]
		public string InitLevelsLang
		{
			get => _initLevelsLang.Unwrap();
			set => _initLevelsLang = value.ToReactString();
		}

        [JsonProperty("moreAppsLastShown")]
        public string MoreAppsLastShown { get; set; }

        [JsonProperty("specialGiftsPerDay")]
        public string SpecialGiftsPerDay { get; set; }

        [JsonProperty("showSpecialGiftPopup")]
        public string ShowSpecialGiftPopup { get; set; }

        [JsonProperty("increaseFreeHintsInterval")]
        public string IncreaseFreeHintsInterval { get; set; }

        [JsonProperty("allLevelsDoneEventSent")]
        public string AllLevelsDoneEventSent { get; set; }

        [JsonProperty("closedDailyMode")]
        public string ClosedDailyMode { get; set; }

        [JsonProperty("closedBooksMode")]
        public string ClosedBooksMode { get; set; }

        [JsonProperty("animationSpeed")]
        public string AnimationSpeed { get; set; }

        [JsonProperty("cpeEventSent")]
        public string CpeEventSent { get; set; }

        [JsonProperty("hasMessagingPermission")]
        public string HasMessagingPermission { get; set; }
		
		[JsonProperty("frenchKeyboardType")]
		public string FrenchKeyboardType { get; set; }

		[JsonProperty("fontSize")]
		private string _fontSize;
		
		[JsonIgnore]
		public string FontSize
		{
			get => _fontSize.Unwrap();
			set => _fontSize = value.ToReactString();
		}
		
		[JsonProperty("userId")]
		private string _userId;

		[JsonIgnore]
		public string UserId
		{
			get => _userId.Unwrap();
			set => _userId = value.ToReactString();
		}

		[JsonProperty("isNewGame")]
		public bool IsNewGame { get; set; }

	}
}
