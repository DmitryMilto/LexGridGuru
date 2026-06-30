using System.Collections.Generic;
using Client.Scripts.React.Enums;
using Cysharp.Threading.Tasks;

namespace Client.Scripts.React.Data
{
	public interface IAsyncLocalStorage
	{
		UniTask<T> LoadAsync<T>(TypeReactFolder folder, string file, bool isMoreLog = false);
		UniTask<bool> ExistsAsync(TypeReactFolder folder, string file);
		UniTask DeleteAsync(TypeReactFolder folder, string file);

		UniTask<List<string>> GetAllLanguagesBackupAsync();
	}
}
