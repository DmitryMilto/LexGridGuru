using System;
using System.Collections.Generic;
using Client.Scripts.React.Extensions;
using Client.Scripts.React.Models.SpecialClass;
using Newtonsoft.Json;

namespace Client.Scripts.React.Models.PersistFiles
{
	/// <summary>
	///     Данные о покупках и подписках пользователя.
	/// </summary>
	[Serializable]
	public class PersistBilling : PersistData
	{
		[JsonProperty("purchased")]
		private string _purchased;

		[JsonProperty("subscribed")]
		private string _subscribed;

		[JsonIgnore]
		public bool Subscribed
		{
			get => bool.TryParse(_subscribed, out var result) && result;
			set => _subscribed = value.ToReactString();
		}

		[JsonProperty("subscriptions")]
		private string _subscriptionsRaw;

		[JsonProperty("products")]
		private string _productsRaw;
		
		[JsonProperty("purchases")]
		private string _purchasesRaw;
		

		[JsonProperty("activeSubscriptions")]
		private string _activeSubscriptionsRaw;
		

		[JsonProperty("testSubscribed")]
		private string _testSubscribed;

		[JsonProperty("bookPurchasesChecked")]
		private string _bookPurchasesChecked;

	}
}
