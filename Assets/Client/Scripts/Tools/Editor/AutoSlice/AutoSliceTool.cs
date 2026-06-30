using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Client.Tools.Editor
{
public class AutoSliceTool
{
    protected enum SliceTypeEnum
    {
        ComparingColors, OnlyComparingAlpha,
    }

    [MenuItem("Tools/Auto 9-Slice/See Documentation", priority = 0)]
    protected static void ShowDocumentationWindow() => EditorWindow.GetWindow( typeof(AutoSlicerWindow), false, "Auto Slicer Documentation" ).Show();

    // %j is the shortcut
    [MenuItem("Tools/Auto 9-Slice/Colors Slice %j", priority = 1)]
    protected static void DoComparingColorsSlice() => DoSlice(SliceTypeEnum.ComparingColors);
    
    [MenuItem("Tools/Auto 9-Slice/Alpha Slice", priority = 2)]
    protected static void DoComparingAlphaSlice() => DoSlice(SliceTypeEnum.OnlyComparingAlpha);
    
    [MenuItem("Tools/Auto 9-Slice/Alpha Slice Average Between Selected Sprites", priority = 3)]
    protected static void DoAverageComparingAlphaSlice()
    {
        var spritePaths = GetSpritePaths();
        if(spritePaths == null) return;
        int left = 0, right = 0, top =  0, bottom = 0;
        foreach (var p in spritePaths)
        {
            var texture2D = GetTexture(p);
            CalculateBordersComparingAlpha(texture2D, out var leftBorder, out var rightBorder, out var topBorder, out var bottomBorder);
            left += leftBorder;
            right += rightBorder;
            top += topBorder;
            bottom += bottomBorder;
        }
        left /= spritePaths.Length;
        right /= spritePaths.Length;
        top /= spritePaths.Length;
        bottom /= spritePaths.Length;
        foreach (var p in spritePaths)
        {
            SetBorders(p, left, right, top, bottom);
        }
        AssetDatabase.Refresh();
    }

    protected static void DoSlice(SliceTypeEnum sliceType)
    {
        var spritePaths = GetSpritePaths();
        if(spritePaths == null) return;

        foreach (var p in spritePaths)
        {
            int leftBorder, topBorder, rightBorder, bottomBorder;
            var texture2D = GetTexture(p);
            switch (sliceType)
            {
                case SliceTypeEnum.OnlyComparingAlpha:
                    CalculateBordersComparingAlpha(texture2D, out leftBorder, out rightBorder, out topBorder, out bottomBorder);
                    break;
                default: //SliceTypeEnum.ComparingColors
                    CalculateBordersComparingColors(texture2D, out leftBorder, out rightBorder, out topBorder, out bottomBorder);
                    break;
                
            }
            SetBorders(p, leftBorder, rightBorder, topBorder, bottomBorder);
        }
        AssetDatabase.Refresh();
    }

    
/// <summary>
/// starting from center, sample iteratively in each direction comparing each N row with 0 row (center)
/// As soon as N'th row is different the previous ones, the border is found
/// </summary>
    static void CalculateBordersComparingColors(Texture2D texture, out int leftBorder, out int rightBorder, out int topBorder, out int bottomBorder)
    {
        Vector2Int center = new Vector2Int(texture.width / 2, texture.height / 2);

        leftBorder = 0;
        for (int x = texture.width / 2; x > -1; x--)
        {
            if (!CompareRow(texture, false, x, (x, y) 
                    => texture.GetPixel(x, y).ApproxEquals(texture.GetPixel(center.x, y))))
            {
                leftBorder = x + 1;
                break;
            }
        }
        
        rightBorder = 0;
        for (int x = texture.width / 2; x < texture.width ; x++)
        {
            if (!CompareRow(texture, false, x, (x, y) 
                    => texture.GetPixel(x, y).ApproxEquals(texture.GetPixel(center.x, y))))
            {
                rightBorder = texture.width - x;
                break;
            }
        }
        
        topBorder = 0;
        for (int y = texture.height / 2; y > -1; y--)
        {
            if (!CompareRow(texture, true, y, (x, y) 
                    => texture.GetPixel(x, y).ApproxEquals(texture.GetPixel(x, center.y))))
            {
                topBorder = y + 1;
                break;
            }
        }
        
        bottomBorder = 0;
        for (int y = texture.height / 2; y < texture.height; y++)
        {
            if (!CompareRow(texture, true, y, (x, y) 
                    => texture.GetPixel(x, y).ApproxEquals(texture.GetPixel(x, center.y))))
            {
                bottomBorder = texture.height - y;
                break;
            }
        }
    }


    
    /// <summary>
    /// only compares alpha
    /// </summary>
    static void CalculateBordersComparingAlpha(Texture2D texture, out int leftBorder, out int rightBorder, out int topBorder, out int bottomBorder)
    {
        Vector2Int center = new Vector2Int(texture.width / 2, texture.height / 2);

        leftBorder = 0;
        for (int x = texture.width / 2; x > -1; x--)
        {
            if (!CompareRow(texture, false, x, (x, y) 
                    => texture.GetPixel(x, y).AlphaApproxEquals(texture.GetPixel(center.x, y))))
            {
                leftBorder = x + 1;
                break;
            }
        }
        
        rightBorder = 0;
        for (int x = texture.width / 2; x < texture.width ; x++)
        {
            if (!CompareRow(texture, false, x, (x, y) 
                    => texture.GetPixel(x, y).AlphaApproxEquals(texture.GetPixel(center.x, y))))
            {
                rightBorder = texture.width - x;
                break;
            }
        }
        
        topBorder = 0;
        for (int y = texture.height / 2; y > -1; y--)
        {
            if (!CompareRow(texture, true, y, (x, y) 
                    => texture.GetPixel(x, y).AlphaApproxEquals(texture.GetPixel(x, center.y))))
            {
                topBorder = y + 1;
                break;
            }
        }
        
        bottomBorder = 0;
        for (int y = texture.height / 2; y < texture.height; y++)
        {
            if (!CompareRow(texture, true, y, (x, y) 
                    => texture.GetPixel(x, y).AlphaApproxEquals(texture.GetPixel(x, center.y))))
            {
                bottomBorder = texture.height - y;
                break;
            }
        }
    }

    static bool CompareRow(Texture2D texture, bool horizontal, int coord2, Func<int, int,  bool> comparator)
    {
        int x = coord2, y = coord2;
        
        for (int coord1 = 0; coord1 < (horizontal ? texture.width : texture.height); coord1++)
        {
            if (horizontal) x = coord1;
            else y = coord1;
            
            if (!comparator(x, y))
            {
                return false;
            }
        }

        return true;
    }
    

    private static Texture2D GetTexture(string path)
    {
        Texture2D texture2D = new Texture2D(1, 1);
        texture2D.LoadImage(File.ReadAllBytes(path));
        int size = Mathf.Max(texture2D.width, texture2D.height);
        switch (size)
        {
            case <= 32:
                ColorCompare.Precision = 0.0001f;
                break;
            case <= 64:
                ColorCompare.Precision = 0.008f;
                break;
            case <= 128:
            default:
                ColorCompare.Precision = 0.01f;
                break;
        }

        return texture2D;
    }

    static void SetBorders(string path, int leftBorder, int rightBorder, int topBorder, int bottomBorder)
    {
        path += ".meta";
        
        string[] allLines = File.ReadAllLines(path);
        bool didntInitValues = true;
        for (var i = 0; i < allLines.Length; i++)
        {
            if (!allLines[i].ToLower().Contains("spriteborder:"))
            {
                continue;
            }

            didntInitValues = false;
            allLines[i] = "  spriteBorder: {x: " +
                          $"{leftBorder}, y: {bottomBorder}, z: {rightBorder}, w: {topBorder}" + "}";
            Debug.Log("Setting " + path.Split("/")[^1] + "\n" + allLines[i]);
            break;
        }

        if (didntInitValues)
        {
            Debug.Log("Couldnt set borders to " + path);
            return;
        }
        
        File.WriteAllLines(path, allLines);
    }
    
    static string[] GetSpritePaths()
    {
        string extension = ".png";
        List<string> spritePaths = new List<string>();
        string[] selectedAssets = Selection.assetGUIDs;

        foreach (var s in selectedAssets)
        {
            var path = AssetDatabase.GUIDToAssetPath(s);
            if (path.EndsWith(extension))
            {
                spritePaths.Add(path);
                continue;
            }

            if (Directory.Exists(path))
            {
                spritePaths.AddRange(Directory.GetFiles(path, "*" + extension, SearchOption.AllDirectories));
            }
        }


        if (spritePaths.Count == 0)
        {
            Debug.LogError("No Sprites Selected");
            return null;
        }

        return spritePaths.ToArray();
    }
}

public static class ColorCompare
{
    public static float Precision { get; set; } = 0.005f;
    public static bool ApproxEquals(this Color x, Color y)
    {
        if (x.Transparent() && y.Transparent()) return true; //invisible difference 2/256 alpha
        x = new Color(x.r, x.g, x.b, x.a);
        x.a -= y.a;
        x.r -= y.r;
        x.g -= y.g;
        x.b -= y.b;

        return Mathf.Abs(x.a + x.r + x.g + x.b) < Precision;
    }

    public static bool AlphaApproxEquals(this Color x, Color y)
    {
        if (x.Transparent() && y.Transparent()) return true; //invisible difference 2/256 alpha
        return Mathf.Abs(x.a - y.a) < Precision;
    }

    private static bool Transparent(this Color x)
    {
        return x.a < 0.008;
    }
}
}
