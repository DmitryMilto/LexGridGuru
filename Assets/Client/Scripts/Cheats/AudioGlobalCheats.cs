#if CHEATS
using JetBrains.Annotations;
using Severex.Cheats;
using Severex.Core.Audio;
using Severex.Core.Audio.Core;

namespace Client.Cheats
{
	[UsedImplicitly]
	public class AudioGlobalCheats : IGlobalCheatsBuilder
	{
		private readonly CheatsWindowController _cheatsWindowController;
		private readonly AudioManager _audioManager;

		public AudioGlobalCheats(CheatsWindowController cheatsWindowController, AudioManager audioManager)
		{
			_cheatsWindowController = cheatsWindowController;
			_audioManager = audioManager;
		}

		public void Build()
		{
			InitAmbientCheats();
			InitSfxCheats();
			InitModesCheats();
		}

		private void InitAmbientCheats()
		{
			// var v = 1f;
			// var s = _cheatsWindowController.GetSection("Ambient", "Audio");
			// s
			// 	.AddSlider("Volume", val => v = val, initialValue: 1)
			// 	.AddLineBreaker()
			// 	.AddButton("Play Menu", () => _audioManager.Ambient.Play(AudioKeys.menu, volume: v))
			// 	.AddButton("Play Game", () => _audioManager.Ambient.Play(AudioKeys.game, volume: v))
			// 	.AddLineBreaker()
			// 	.AddButton("Fade In Menu", () => _audioManager.Ambient.Play(AudioKeys.menu, FadeParams.Linear(10f), volume: v))
			// 	.AddButton("Fade In Game", () => _audioManager.Ambient.Play(AudioKeys.game, FadeParams.Linear(10f), volume: v))
			// 	.AddLineBreaker()
			// 	.AddLineBreaker()
			// 	.AddButton("Stop", () => _audioManager.Ambient.Stop())
			// 	.AddButton("Fade", () => _audioManager.Ambient.Stop(FadeParams.Linear(10f)))
			// 	;
		}

		private void InitSfxCheats()
		{
			// var s = _cheatsWindowController.GetSection("SFX", "Audio");
			// s
			// 	.AddButton("Tap", () => _audioManager.Sfx.Play(AudioKeys.click))
			// 	.AddButton("Win Animation", () => _audioManager.Sfx.Play(AudioKeys.win_animation))
			// 	.AddLineBreaker()
			// 	.AddButton("Win Animation (no multiple)", () => _audioManager.Sfx.Play(AudioKeys.win_animation, allowMultiple: false))
			// 	.AddButton("Win Animation (volume 0.5)", () => _audioManager.Sfx.Play(AudioKeys.win_animation, volume: 0.5f))
			// 	.AddButton("Win Animation (pitch 0.5)", () => _audioManager.Sfx.Play(AudioKeys.win_animation, pitch: 0.5f))
			// 	;
		}

		private void InitModesCheats()
		{
			var s = _cheatsWindowController.GetSection("Modes", "Audio");
			s
				.AddHeader("Saved")
				.AddDynamicLabel(() => $"Music: {(_audioManager.Ambient.DebugEnabledModel ? "Yes" : "No")}")
				.AddDynamicLabel(() => $"Sfx: {(_audioManager.Sfx.DebugEnabledModel ? "Yes" : "No")}")
				.AddLineBreaker()
				.AddHeader("Runtime")
				.AddToggle("Music", isOn => _audioManager.Ambient.Enabled = isOn, isOn: _audioManager.Ambient.Enabled)
				.AddToggle("Sfx", isOn => _audioManager.Sfx.Enabled = isOn, isOn: _audioManager.Sfx.Enabled)
				;
		}
	}
}
#endif
