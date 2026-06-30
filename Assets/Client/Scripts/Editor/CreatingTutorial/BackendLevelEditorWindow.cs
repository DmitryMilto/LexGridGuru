#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Client.CreatingTutorial
{
    public class BackendLevelEditorWindow : EditorWindow
    {
        private string language = "en";
        private readonly List<string> levelLanguages = new();
        private string phrase = "";
        private string saveDirectory = Application.streamingAssetsPath + "/embedded/tutorial";
        private Vector2 scroll;

        // private List<BackendLevel> levels = new List<BackendLevel>();
        private int selectedLevel = 0;
        private string solution = "";

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Уровни:", EditorStyles.boldLabel);

            // Переключение между уровнями
            EditorGUILayout.BeginHorizontal();
            // for (int i = 0; i < levels.Count; i++)
            // {
            //     if (GUILayout.Toggle(selectedLevel == i, $"Уровень {i + 1}", "Button"))
            //         selectedLevel = i;
            // }
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Добавить уровень"))
                // levels.Add(new BackendLevel());
                levelLanguages.Add("en");
            // selectedLevel = levels.Count - 1;
            // if (GUILayout.Button("Удалить уровень") && levels.Count > 1)
            // {
            //     levels.RemoveAt(selectedLevel);
            //     levelLanguages.RemoveAt(selectedLevel);
            //     selectedLevel = Mathf.Clamp(selectedLevel, 0, levels.Count - 1);
            // }

            // if (levels.Count > 0)
            // {
            //     DrawLevelEditor(levels[selectedLevel]);
            // }

            GUILayout.FlexibleSpace();

            // Нижняя панель
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Папка сохранения:", GUILayout.Width(120));
            saveDirectory = EditorGUILayout.TextField(saveDirectory);
            if (GUILayout.Button("...", GUILayout.Width(30)))
            {
                var path = EditorUtility.OpenFolderPanel("Выберите папку", saveDirectory, "");
                if (!string.IsNullOrEmpty(path))
                    saveDirectory = path;
            }

            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Сохранить все уровни", GUILayout.Height(30))) SaveAllLevels();
        }
        // private System.Collections.Generic.List<LevelBackendWord> words = new();

        [MenuItem("Tools/Backend Level Editor")]
        public static void ShowWindow()
        {
            GetWindow<BackendLevelEditorWindow>("Backend Level Editor");
        }

        // private void DrawLevelEditor(BackendLevel level)
        // {
        //     EditorGUILayout.LabelField("Редактирование уровня", EditorStyles.boldLabel);
        //     level.Phrase = EditorGUILayout.TextField("Phrase", level.Phrase);
        //     level.Solution = EditorGUILayout.TextField("Solution", level.Solution);
        //     levelLanguages[selectedLevel] = EditorGUILayout.TextField("Language", levelLanguages[selectedLevel]);
        //
        //     EditorGUILayout.Space();
        //     EditorGUILayout.LabelField("Слова:", EditorStyles.boldLabel);
        //     
        //     for (int i = 0; i < level.Words.Count; i++)
        //     {
        //         var word = level.Words[i];
        //         EditorGUILayout.BeginVertical("box");
        //         word.Question = EditorGUILayout.TextField("Вопрос", word.Question);
        //         word.Word = EditorGUILayout.TextField("Слово", word.Word);
        //         word.Mask = EditorGUILayout.TextField("Маска", word.Mask);
        //         if (GUILayout.Button("Удалить слово"))
        //         {
        //             level.Words.RemoveAt(i);
        //             break;
        //         }
        //         EditorGUILayout.EndVertical();
        //     }
        //
        //     if (GUILayout.Button("Добавить слово"))
        //     {
        //         level.Words.Add(new LevelBackendWord());
        //     }
        // }

        private void SaveAllLevels()
        {
            // for (int i = 0; i < levels.Count; i++)
            // {
            //     var level = levels[i];
            //     var lang = levelLanguages[i];
            //     if (string.IsNullOrEmpty(lang))
            //     {
            //         EditorUtility.DisplayDialog("Ошибка", "У каждого уровня должен быть указан язык!", "OK");
            //         return;
            //     }
            //     string fileName = Path.Combine(saveDirectory, $"{lang}_tutor.bin");
            //     using (var file = File.Create(fileName))
            //     {
            //         level.WriteTo(file);
            //     }
            // }
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Сохранено", $"Все уровни сохранены в папке: {saveDirectory}", "OK");
        }
    }
}
#endif