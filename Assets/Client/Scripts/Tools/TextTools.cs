using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ClientMigration.Scripts;
using Severex.Core.Tools;
using TMPro;
using UnityEngine;

namespace Client.Scripts.Tools
{
	public static class TextTools
	{
		public static bool IsPunctSymbol(char symbol)
		{
			int charCode = symbol;

			// Проверка: от 33 до 63 включительно, либо длинное тире (эм-даш, символ '—')
			return charCode is >= 32 and < 64 || symbol == '—';
		}

		/// </summary>
		// public static List<List<string>> WrapTextToWordLists(string text, int maxLineLength)
		// {
		// 	if (maxLineLength < 1)
		// 		throw new ArgumentException("maxLineLength должен быть ≥ 1", nameof(maxLineLength));
		//
		// 	var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		// 	var lines = new List<List<string>>();
		// 	var currentLineWords = new List<string>();
		// 	int currentLineLength = 0;
		//
		// 	foreach (var word in words)
		// 	{
		// 		if (word.Length > maxLineLength)
		// 			throw new ArgumentException($"Слово '{word}' длинее максимальной длины строки {maxLineLength}");
		//
		// 		if (currentLineWords.Count == 0)
		// 		{
		// 			currentLineWords.Add(word);
		// 			currentLineLength = word.Length;
		// 		}
		// 		else if (currentLineLength + 1 + word.Length <= maxLineLength)
		// 		{
		// 			currentLineWords.Add(word);
		// 			currentLineLength += 1 + word.Length;
		// 		}
		// 		else
		// 		{
		// 			lines.Add(new List<string>(currentLineWords));
		// 			currentLineWords.Clear();
		// 			currentLineWords.Add(word);
		// 			currentLineLength = word.Length;
		// 		}
		// 	}
		//
		// 	if (currentLineWords.Count > 0)
		// 		lines.Add(new List<string>(currentLineWords));
		//
		// 	return lines;
		// }

		/// <summary>
		/// Разбивает предложение на список слов (List<string>), где слово — последовательность
		/// букв, запятых или дефисов.
		/// </summary>
		// public static List<string> SplitToWords(string text)
		// {
		// 	if (text == null)
		// 		throw new ArgumentNullException(nameof(text));
		//
		// 	// Ищем последовательности букв (любой прописной или строчной буквы Unicode),
		// 	// запятых и дефисов
		// 	var matches = Regex.Matches(text, "[\\p{L},-]+");
		// 	var words = new List<string>(matches.Count);
		//
		// 	foreach (Match match in matches)
		// 	{
		// 		words.Add(match.Value.ToUpper());
		// 	}
		//
		// 	return words;
		// }

		public static List<string> WrapText(string text, int maxLineLength, float spaceWidth = 0.5f)
		{
			if (maxLineLength < 1)
				throw new ArgumentException("maxLineLength должен быть ≥ 1", nameof(maxLineLength));

			var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			var lines = new List<string>();
			var currentLine = new System.Text.StringBuilder();

			float currentLineLength = 0f;

			foreach (var word in words)
			{
				// Если одно слово длиннее maxLineLength — можно либо бросить исключение,
				// либо поместить его целиком в отдельную строку.
				if (word.Length > maxLineLength)
					throw new ArgumentException($"Слово \"{word}\" длинее максимальной длины строки {maxLineLength}");

				if (currentLine.Length == 0)
				{
					// первая строка: просто добавляем слово
					currentLine.Append(word);
					currentLineLength += word.Length;
				}
				else
				{
					// проверяем, влезет ли ещё слово с пробелом
					if (currentLineLength + spaceWidth + word.Length <= maxLineLength)
					{
						currentLineLength += word.Length + spaceWidth;
						currentLine.Append(' ').Append(word);
					}
					else
					{
						// сохраняем накопленную строку и начинаем новую
						lines.Add(currentLine.ToString());
						currentLine.Clear();
						currentLineLength = word.Length;
						currentLine.Append(word);
					}
				}
			}

			// не забываем последнюю строку
			if (currentLine.Length > 0)
				lines.Add(currentLine.ToString());

			return lines;
		}

		public static List<string> SplitTextIntoWords(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
				return new List<string>();

			// Слова с дефисом, отдельные тире (— или -), остальные слова
			var matches = Regex.Matches(input,
				@"[\w’':`,]+(?:-[\w’':`,]+)*|(?<!\S)[—-](?!\S)",
				RegexOptions.CultureInvariant);

			var words = new List<string>(matches.Count);

			foreach (Match match in matches)
			{
				words.Add(KeyboardData.ToUpperCase(match.Value));
			}

			return words;
		}
	}
}