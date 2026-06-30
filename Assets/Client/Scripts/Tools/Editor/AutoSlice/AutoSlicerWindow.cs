using UnityEditor;
using UnityEngine;

namespace Client.Tools.Editor
{
    public class AutoSlicerWindow : EditorWindow
    {
        private Vector2 _scroll;

        void OnGUI()
        {
            GUI.skin.label.fontSize = 15;

            _scroll = GUILayout.BeginScrollView(_scroll);
            GUILayout.Space(10);
            GUILayout.Label(
                "This tool is used to automatically 9-slice sprites, works best for slicing rounded squares");
            GUILayout.Space(20);
            GUILayout.Label("How to use:");
            GUILayout.Label("1. Select sprite assets in Project (folder selection is supported)");
            GUILayout.Label("2. Choose slicing type");
            GUILayout.Label(
                "3. The tool will automatically calculate the borders of selected sprites and update their .meta files");
            GUILayout.Space(20);
            GUILayout.Label("Slicing types:");
            GUILayout.Label("1. Color Slice: ");
            GUILayout.Label(
                "    Starting from the center of the image, iterates in rows in each direction, comparing pixels' color to the center row. As soon as the color is different, the border is found.");
            GUILayout.Label("2. Alpha Slice: ");
            GUILayout.Label("    The same, but only compares alpha.");
            GUILayout.Label("3. Alpha Slice Average between selected sprites: ");
            GUILayout.Label(
                "    Calculates the border of all selected sprites, then averages it and applies the result to all selected sprites. Useful if you need all sprites to have the same border.");
            GUILayout.Space(10);
            GUILayout.EndScrollView();
        }
    }
}
