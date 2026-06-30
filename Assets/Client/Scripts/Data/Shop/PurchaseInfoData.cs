namespace Client.Scripts.Data.Shop
{
	public struct PurchaseInfoData
	{
		public PurchaseType Type;
		public string Title;
		public string Price;
		public string ProductId;
		public bool IsActive;
	}

	public struct ExpertPassShopData
	{
		public int Count;
		public bool IsBought;
	}
}
