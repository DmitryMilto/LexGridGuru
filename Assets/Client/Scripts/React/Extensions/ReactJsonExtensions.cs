using System;
using System.Collections.Generic;
using System.Linq;
using Client.Scripts.React.Data;
using Client.Scripts.React.Data.Backups;
using Client.Scripts.React.Models;
using Client.Scripts.React.Models.PersistFiles;
using Client.Scripts.React.Models.Themes;
using Client.Scripts.React.Models.Themes.Main;
using Newtonsoft.Json;
using Severex.Core.Tools.Extensions;
using ThemeData = Client.Protobuf.ThemeData;

namespace Client.Scripts.React.Extensions
{
	public static class ReactJsonExtensions
	{
		public static ReactThemes ToReactThemes(this PersistThemes scr) =>
			new ReactThemes
			{
				Theme = scr.Theme,
				ThemeIndex = scr.ThemeIndex,
				ExpectedIndex = scr.ExpectedIndex,
				LoopedIndex = scr.LoopedIndex,
				NextTheme = scr.NextTheme,
				TodayDate = scr.TodayDate,
				TodayThemes = scr.TodayThemes,
				TodayCompletedThemesCount = scr.TodayCompletedThemesCount,
				ActiveTodayThemeIndex = scr.ActiveTodayThemeIndex,
				IsThemesLoading = scr.IsThemesLoading,
				ModeLevels = scr.ModeLevels,
				ModeWords = scr.ModeWords,
				IsNewGame = scr.IsNewGame,
				ThemesMapping = scr.ThemesMapping,
			};
		

		public static ReactLeaderboard ToReactLeaderboard(this PersistLeaderBoard src)
		{
			return new ReactLeaderboard
			{
				UserPoints = int.TryParse(src.UserPoints, out var up) ? up : 0,
				UserRank = src.UserRank,
				PreviosRank = src.PreviosRank,
				PreviosPoints = int.TryParse(src.PreviosPoints, out var pp) ? pp : 0,
				UserName = src.UserName,
				LeaderboardUsers = src.LeaderboardUsers,
				LastLeaderboardUpdate = long.TryParse(src.LastLeaderboardUpdate, out var llu) ? llu : 0,
			};
		}

		public static ReactLevelData ToReactLevelData(this PersistLevel level) =>
			new()
			{
				Phrase = level.Phrase?.Trim('"'),
				SolutionWords = Deserialize<List<WordData>>(level.SolutionWords),
				SolutionLines = Deserialize<List<List<int>>>(level.SolutionLines),
				SolutionStr = level.SolutionStr?.Trim('"'),
				TableWords = Deserialize<List<QuestionWordData>>(level.TableWords),
				Symbols = Deserialize<Dictionary<string, ReactSymbol>>(level.Symbols),
				SymbolsByIndex = Deserialize<Dictionary<string, List<string>>>(level.SymbolsByIndex),
				TableWordsLength = int.TryParse(level.TableWordsLength, out var twl) ? twl : 0,
				ActiveIndex = int.TryParse(level.ActiveIndex, out var ai) ? ai : (int?)null,
				ActiveId = level.ActiveId?.Trim('"'),
				ActiveSolutionWordIndex = int.TryParse(level.ActiveSolutionWordIndex, out var aswi) ? aswi : (int?)null,
				ActiveTableWordIndex = int.TryParse(level.ActiveTableWordIndex, out var atwi) ? atwi : (int?)null,
				CorrectIndexList = Deserialize<List<int>>(level.CorrectIndexList),
				StartTime = long.TryParse(level.StartTime, out var st) ? st : (long?)null,
				ElapsedTime = int.TryParse(level.ElapsedTime, out var et) ? et : 0,
				IsPause = bool.TryParse(level.IsPause, out var ip) && ip,
				WordFailCount = int.TryParse(level.WordFailCount, out var wfc) ? wfc : 0,
				HideCurrentSymbol = bool.TryParse(level.HideCurrentSymbol, out var hcs) && hcs,
				LastHintIndex = int.TryParse(level.LastHintIndex, out var lhi) ? lhi : (int?)null,
				LevelCompleted = bool.TryParse(level.LevelCompleted, out var lc) && lc,
				Lang = level.Lang?.Trim('"'),
				PlayReactionSuccess = bool.TryParse(level.PlayReactionSuccess, out var prs) && prs,
				PlayReactionCellSuccess =
					bool.TryParse(level.PlayReactionCellSuccess, out var prcs) && prcs,
				PlayReactionFail = bool.TryParse(level.PlayReactionFail, out var prf) && prf,
				LongAnswers = bool.TryParse(level.LongAnswers, out var la) && la,
				WaitingWordAnimation = bool.TryParse(level.WaitingWordAnimation, out var wwa) && wwa,
				SymbolsTypes = Deserialize<List<object>>(level.SymbolsTypes),
				Mistakes = int.TryParse(level.Mistakes, out var mistakes) ? mistakes : (int?)null,
				Checks = Deserialize<object>(level.Checks),
				ChecksAvailable = bool.TryParse(level.ChecksAvailable, out var checksAvailable) && checksAvailable,
				LastSymbolWrong = bool.TryParse(level.LastSymbolWrong, out var lastSymbolWrong) && lastSymbolWrong,
				ActiveSymbols = Deserialize<List<string>>(level.ActiveSymbols),
				InactiveSymbols = Deserialize<List<string>>(level.InactiveSymbols),
				FilledCells = bool.TryParse(level.FilledCells, out var filledCells) && filledCells,
				CheckAnimationInProcess =
					bool.TryParse(level.CheckAnimationInProcess, out var checkAnimationInProcess)
					&& checkAnimationInProcess,
				CheckAnimationState = Deserialize<List<object>>(level.CheckAnimationState),
				MistakeSymbolAnimationId = level.MistakeSymbolAnimationId?.Trim('"'),
				KeyboardTutorialStep2 =
					int.TryParse(level.KeyboardTutorialStep2, out var keyboardTutorialStep2)
						? keyboardTutorialStep2
						: 0,
				LevelIndex = level.LevelIndex,
				LevelTitle = level.LevelTitle?.Trim('"'),
				CompletedLevels = Deserialize<List<int>>(level.CompletedLevels),
				ShowLoader = bool.TryParse(level.ShowLoader, out var showLoader) && showLoader,
				LevelImagePath = level.LevelImagePath?.Trim('"'),
				AllLevelsDoneEventSent = bool.TryParse(level.AllLevelsDoneEventSent, out var alde) ? alde : (bool?)null,
				Persist = level.Persist
			};
		

		private static T Deserialize<T>(string value)
		{
			if (string.IsNullOrEmpty(value) || value == "null")
				return default;

			return JsonConvert.DeserializeObject<T>(value);
		}
	}
}
