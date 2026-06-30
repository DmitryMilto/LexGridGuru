using Cysharp.Threading.Tasks;
using Severex.Core.Localizations;

namespace Client.Scripts.DataManger.Services.Interfaces
{
	public interface IGlobalReInitable
	{
		public UniTask ReInit(SystemLanguageSeverex language);
	}
}
