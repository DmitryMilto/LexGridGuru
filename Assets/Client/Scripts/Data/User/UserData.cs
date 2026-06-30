using Severex.Core.Localizations;
using Severex.Core.Tools;

public partial class UserData
{
	private const TutorialType FIRST_GAMEPLAY_STEP_START = TutorialType.FirstGameplayNumbersLetters;
	private const TutorialType FIRST_GAMEPLAY_STEP_END = TutorialType.FirstGameplayEnterThirdLetter;

	public bool HighlightCellsSelectionEnabled
	{
		get => GetValueFromMask(Modes, (int)UserDataModeFlags.HighlightCellsSelectionEnabled);
		set => Modes = SetValueToMask(Modes, (int)UserDataModeFlags.HighlightCellsSelectionEnabled, value);
	}

	public bool OneHandEnabled
	{
		get => !GetValueFromMask(Modes, (int)UserDataModeFlags.OneHandEnabled);
		set => Modes = SetValueToMask(Modes, (int)UserDataModeFlags.OneHandEnabled, !value);
	}

	public bool IsTutorialCompleted
	{
		get => GetValueFromMask(TutorialId, (int)TutorialType.FirstGameplayCompletedTutorial);
		set => TutorialId = SetValueToMask(TutorialId, (int)TutorialType.FirstGameplayCompletedTutorial, value);
	}

	public bool IsFirstGameplayTutorialStepCompleted(TutorialType stepType)
	{
		if (!IsFirstGameplayTutorialStep(stepType)) return false;

		return GetValueFromMask(TutorialId, (int)stepType);
	}

	public void SetFirstGameplayTutorialStepCompleted(TutorialType stepType, bool value)
	{
		if (!IsFirstGameplayTutorialStep(stepType)) return;

		TutorialId = SetValueToMask(TutorialId, (int)stepType, value);
	}

	public void SetAllFirstGameplayTutorialStepsCompleted(bool value)
	{
		for (var step = (int)FIRST_GAMEPLAY_STEP_START; step <= (int)FIRST_GAMEPLAY_STEP_END; step++)
		{
			var stepType = (TutorialType)step;
			TutorialId = SetValueToMask(TutorialId, (int)stepType, value);
		}
	}

	public TutorialType GetCurrentFirstGameplayTutorialStep()
	{
		for (var step = (int)FIRST_GAMEPLAY_STEP_START; step <= (int)FIRST_GAMEPLAY_STEP_END; step++)
		{
			var stepType = (TutorialType)step;
			if (!IsFirstGameplayTutorialStepCompleted(stepType))
				return stepType;
		}

		return TutorialType.FirstGameplayCompletedTutorial;
	}

	public void ResetFirstGameplayTutorialStepsProgress() => SetAllFirstGameplayTutorialStepsCompleted(false);
    
	public bool IsGreenKeyboardLettersTutorialCompleted
	{
		get => GetValueFromMask(TutorialId, (int)TutorialType.GreenKeyboardLetters);
		set => TutorialId = SetValueToMask(TutorialId, (int)TutorialType.GreenKeyboardLetters, value);
	}
	public bool IsTellEnteringLetterIntroPhraseTutorialCompleted
	{
		get => GetValueFromMask(TutorialId, (int)TutorialType.TellEnteringLetterIntroPhrase);
		set => TutorialId = SetValueToMask(TutorialId, (int)TutorialType.TellEnteringLetterIntroPhrase, value);
	}
	
	public bool IsUsedHintTutorialCompleted
	{
		get => GetValueFromMask(TutorialId, (int)TutorialType.UsedHint);
		set => TutorialId = SetValueToMask(TutorialId, (int)TutorialType.UsedHint, value);
	}

	public bool IsExplanationMistakesTutorialCompleted
	{
		get => GetValueFromMask(TutorialId, (int)TutorialType.ExplanationMistakes);
		set => TutorialId = SetValueToMask(TutorialId, (int)TutorialType.ExplanationMistakes, value);
	}
	
	public bool GetLangOfferShown(SystemLanguageSeverex language) => GetValueFromMask(LangOffersId, (int)language);

	public void SetLangOfferShown(SystemLanguageSeverex language, bool value) =>
		LangOffersId = SetValueToMask(LangOffersId, (int)language, value);

	private bool IsFirstGameplayTutorialStep(TutorialType stepType) =>
		stepType >= FIRST_GAMEPLAY_STEP_START && stepType <= FIRST_GAMEPLAY_STEP_END;

	private bool GetValueFromMask(uint mask, int index) => BitmaskHelper.Get(mask, index);
	private uint SetValueToMask(uint mask, int index, bool value) => BitmaskHelper.Set(mask, index, value);
}

public enum TutorialType
{
	FirstGameplayCompletedTutorial = 0,
	FirstGameplayNumbersLetters = 1,
	FirstGameplayFocusFirstWord = 2,
	FirstGameplayEnterFirstLetter = 3,
	FirstGameplayGreenKeyboardSecondLetter = 4,
	FirstGameplayEnterThirdLetter = 5,

	GreenKeyboardLetters,
	TellEnteringLetterIntroPhrase,
	UsedHint,
	ExplanationMistakes
}

public enum UserDataModeFlags
{
	Daily,
	Books,
	HighlightCellsSelectionEnabled,
	OneHandEnabled
}
