using System;
using System.Collections.Generic;
using Client.UI.DynamicLibrary;
using UnityEngine;

namespace Client.UI.ImageView
{
    public class DynamicLibraryExample : MonoBehaviour
    {
        [SerializeField] private BaseDynamicLibrary _dynamicLibrary;

        private void Start()
        {
            var list = new List<IInfoKey>()
            {
                new BaseDynamicLibraryItemInfo(1),
                new BaseDynamicLibraryItemInfo(2),
                new BaseDynamicLibraryItemInfo(3),
                new BaseDynamicLibraryItemInfo(4),
                new BaseDynamicLibraryItemInfo(5),
                new BaseDynamicLibraryItemInfo(6),
                new BaseDynamicLibraryItemInfo(7),
                new BaseDynamicLibraryItemInfo(8),
                new BaseDynamicLibraryItemInfo(9),
                new BaseDynamicLibraryItemInfo(10),
                new BaseDynamicLibraryItemInfo(11),
                new BaseDynamicLibraryItemInfo(12),
                new BaseDynamicLibraryItemInfo(13),
                new BaseDynamicLibraryItemInfo(14),
                new BaseDynamicLibraryItemInfo(15),
                new BaseDynamicLibraryItemInfo(16),
            };

            _dynamicLibrary.Initialize(list , OnClick);
        }

        private void OnClick(IInfoKey info, int index)
        {
            Debug.LogWarning($"[TEST] OnClick: {info.Key}, index = {index}");
        }
    }
}