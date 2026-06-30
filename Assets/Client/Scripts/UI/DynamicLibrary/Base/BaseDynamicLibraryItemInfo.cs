namespace Client.UI.DynamicLibrary
{
    public class BaseDynamicLibraryItemInfo : IInfoKey
    {
        public long Key { get; }

        public BaseDynamicLibraryItemInfo(long key)
        {
            Key = key;
        }
    }
}