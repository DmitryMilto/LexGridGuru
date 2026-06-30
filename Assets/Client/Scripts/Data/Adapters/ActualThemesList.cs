using System;
using System.Collections.Generic;
using System.Linq;
using Client.Scripts.Data;
using Severex.Core.Tools;

namespace Client.Protobuf
{
	public partial class ActualThemesList
	{
		// Максимальный размер очереди (можно вынести в конфиг для A/B теста)
		private const int MaxQueueSize = 4;

		/// <summary>
		/// Добавляет элемент в очередь. Если достигнут лимит — удаляет первый (FIFO).
		/// </summary>
		public void Enqueue(ThemeData theme)
		{
			if (theme == null)
			{
				DDebug.LogError("Can't add null");

				return;
			}

			// Если достигли лимита — удаляем старейший элемент
			if (ThemesData.Count >= MaxQueueSize)
			{
				ThemesData.RemoveAt(0);
			}

			ThemesData.Add(theme);
		}

		/// <summary>
		/// Извлекает и удаляет первый элемент из очереди.
		/// </summary>
		public ThemeData Dequeue()
		{
			if (ThemesData.Count == 0)
			{
				DDebug.LogError("Queue is empty.");
				return null;
			}

			var first = ThemesData[0];
			ThemesData.RemoveAt(0);

			return first;
		}

		/// <summary>
		/// Возвращает первый элемент очереди без удаления.
		/// </summary>
		public ThemeData Peek()
		{
			if (ThemesData.Count == 0)
			{
				DDebug.LogError("Queue is empty.");

				return null;
			}

			return ThemesData[0];
		}

		/// <summary>
		/// Полностью очищает очередь.
		/// </summary>
		public void Clear()
		{
			ThemesData.Clear();
		}

		/// <summary>
		/// Возвращает количество элементов в очереди.
		/// </summary>
		public int Count => ThemesData.Count;

		/// <summary>
		/// Проверяет, достигнут ли лимит очереди.
		/// </summary>
		public bool IsFull => ThemesData.Count >= MaxQueueSize;

		/// <summary>
		/// Проверяет, пуста ли очередь.
		/// </summary>
		public bool IsEmpty => ThemesData.Count == 0;

		/// <summary>
		/// Возвращает текущие элементы очереди как IReadOnlyList (без копирования).
		/// </summary>
		public IReadOnlyList<ThemeData> AsReadOnly() => ThemesData;
	}
}
