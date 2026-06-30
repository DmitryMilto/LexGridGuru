# DevScreenshots

## Что это

Система dev-скринов собирает набор UI-экранов и сохраняет их в:

`PersistentPath/Screenshots/<Language>/`

Система компилируется только в связке:

- `RT_DEV`
- `CHEATS`

Основной оркестратор:

- [DevScreenshots.cs](DevScreenshots.cs)

Клиентская реализация для переключения языков:

- [ClientDevScreenshots.cs](ClientDevScreenshots.cs)

## Как работает пайплайн

1. Пользователь запускает скрины из cheat section `Screenshots`.
2. Стартует screenshot-session.
3. На время всей сессии:
   - скрывается `CheatsCanvas`
   - скрываются debug/cheat кнопки на `GameWindow` и `TutorialWindow`
   - отключаются raycasters
4. Система проходит провайдеры по `Priority`.
5. Для каждого экрана:
   - выполняет `PrepareWindowAction` или `CustomScreenshotAction`
   - открывает нужное окно
   - ждёт `WaitForReadyCondition` или локальный custom wait
   - ждёт screen delay
   - делает `ScreenCapture.CaptureScreenshotAsTexture`
   - сохраняет PNG
   - делает cleanup окон/попапов/splash-окон
6. После завершения сессии:
   - UI читов возвращается
   - raycasters включаются обратно
   - открывается `MainMenu`

## Timeout и защита от зависаний

Общий guard:

- [DevScreenshotsGuard.cs](DevScreenshotsGuard.cs)

Поведение:

- timeout на ожидания и долгие async-flow: `3` секунды
- при timeout пишется `DDebug.LogError(...)`
- текущий экран пропускается
- очередь продолжает делать следующие скрины

## Общие настройки

Модель экрана:

- [ScreenshotSettings.cs](ScreenshotSettings.cs)

Интерфейсы:

- [IDevScreenshotsProvider.cs](IDevScreenshotsProvider.cs)
- [IDevScreenshotsExecutor.cs](IDevScreenshotsExecutor.cs)

Общие правила:

- базовая задержка перед скрином: `1` секунда
- между tutorial/custom шагами тоже используется задержка
- cleanup закрывает:
  - fullscreen windows
  - popups/popovers
  - `Splash` layer

## Провайдеры

### Core

Файл:

- [CoreDevScreenshotsProvider.cs](CoreDevScreenshotsProvider.cs)

Экраны:

- `MenuWindow`
- `GameWindow_AllStates`
- `GameWindow_NoAds_OneHand`
- `GameWindow_1Mistake_4Lives`
- `WinWindow_Initial`
- `WinWindow_Scrolled`
- `DailyCompetitionWindow`

Особенности:

- для `GameWindow` level tutorials не запускаются, пока активна `DevScreenshots.IsScreenshotSessionActive`
- `GameWindow` состояния задаются через `GameWindow.ApplyScreenshotState_Cheat(...)`
- `WinWindow` скрины подготавливают факт-картинку и могут скроллить окно вниз

### Base Tutorial

Файл:

- [TutorialDevScreenshotsProvider.cs](TutorialDevScreenshotsProvider.cs)

Экраны:

- `TutorialWindow`
- `WinWindow_Tutorial`

Что делает:

- `TutorialWindow` делает серию файлов:
  - `TutorialWindow_Step_1`
  - `TutorialWindow_Step_2`
  - `TutorialWindow_Step_3`
  - `TutorialWindow_Step_4`
  - `TutorialWindow_Step_5`
- `WinWindow_Tutorial` открывает `WinWindow` c `IsTutorial = true` и ждёт tutorial-state кнопки

### Player Meta

Файл:

- [PlayerMetaDevScreenshotsProvider.cs](PlayerMetaDevScreenshotsProvider.cs)

Экраны:

- `StatisticsWindow`
- `LeaderboardWindow_AllButtons`
- `LeaderboardWindow_NoSubscription`
- `SelectLanguageWindow`

Особенности:

- `LeaderboardWindow` состояния задаются через `LeaderboardWindow.ApplyButtonsState_Cheat(...)`

### Popups

Файл:

- [PopupsDevScreenshotsProvider.cs](PopupsDevScreenshotsProvider.cs)

Экраны:

- `SettingsWindow_Menu`
- `SettingsWindow_Game`
- `ShopWindow`
- `SpecialOfferWindow`
- `TermsWindow`
- `StartGamePopup`
- `ExitGameWindow`
- `ExitWindow`
- `PrivacyBottomPopup`
- `DeleteAccountBottomPopup`
- `ChangeLanguageBottomPopup`
- `ChangeLanguageConfirmationPopup`
- `ChangeFontSizePopup`
- `SetKeyboardTypePopup`
- `LoadingLevelPopup`
- `NoInternetConnectionWindow`
- `NoVideoAvailableWindow`
- `NativeWindowLoadingPopup`
- `MistakesLimitPopover`
- `NotEnoughLivesWindow`
- `SubscriptionHintsPopover`
- `NewLanguagePopover`
- `PopoverWithoutBanner`

Особенности:

- menu popup-ы открываются от `MenuWindow`
- game popup-ы открываются от `GameWindow`
- settings popup-ы открываются поверх `SettingsWindow`
- для popup flow используются отдельные helper-сценарии, а не только прямой `OpenWindowAction`

### Mini Tutorials

Файл:

- [GameplayLevelTutorialsDevScreenshotsProvider.cs](GameplayLevelTutorialsDevScreenshotsProvider.cs)

Экраны:

- `GreenKeyboardLettersTutorial`
- `TellEnteringLetterIntroPhraseTutorial`
- `UsedHintTutorial`
- `ExplanationMistakesTutorial`
- `HowToPlayPopover`

Особенности:

- провайдер открывает `GameWindow`
- вручную запускает mini tutorial
- ждёт нужное tutorial окно
- делает скрин
- продолжает сценарий дальше
- `HowToPlayPopover` снимается по слайдам:
  - `HowToPlayPopover_Slide_1`
  - `HowToPlayPopover_Slide_2`
  - `HowToPlayPopover_Slide_3`

## Cheat-хелперы для визуальных состояний

Используются только для screenshot flow.

Файлы:

- [GameWindow.cs](../../Windows/GameWindow.cs)
- [LivesCurrencyPanel.cs](../../UI/Currencies/LivesCurrencyPanel.cs)
- [LeaderboardWindow.cs](../../Windows/LeaderboardWindow.cs)
- [WinWindow.cs](../../Windows/WinWindow.cs)

Что они делают:

- `GameWindow.ApplyScreenshotState_Cheat(...)`
  - показывает/скрывает `NoAds`
  - включает/выключает `OneHandPanel`
  - выставляет lives-представление
  - выставляет число ошибок в `MistakeWidget`
- `LivesCurrencyPanel.ApplyScreenshotState_Cheat(...)`
  - показывает нужное количество жизней без изменения реального player state
- `LeaderboardWindow.ApplyButtonsState_Cheat(...)`
  - управляет видимостью ad/subscription кнопок
- `WinWindow.WaitForReady_CheatAsync()`
- `WinWindow.ScrollDown_CheatAsync()`
- `WinWindow.WaitForTutorialButtonState_CheatAsync()`

## Переключение языков

В `ALL languages` режиме:

- сохраняется исходный язык
- приложение реинициализируется по каждому `AppLocalization.SUPPORT_LANGUAGES`
- для каждого языка снимается полный набор экранов
- в конце делается reinit обратно на исходный язык

## Где регистрируется

DI-регистрация:

- [ClientLifetimeScope.cs](../../VContainer/ClientLifetimeScope.cs)

Важно:

- screenshot providers и `ClientDevScreenshots` регистрируются только под `RT_DEV && CHEATS`

## Что смотреть, если что-то не работает

1. Есть ли `DDebug.LogError` по timeout.
2. Открылось ли нужное окно через `WindowsManager.IsOpened<T>()`.
3. Не остался ли `Splash`/popup после предыдущего экрана.
4. Для tutorial flow:
   - дошёл ли tutorial до нужного step
   - открылось ли tutorial window
   - переключился ли `HowToPlayPopover` на следующий слайд
5. Для `WinWindow`:
   - загрузилась ли факт-картинка
   - включился ли scroll
