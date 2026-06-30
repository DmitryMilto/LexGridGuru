using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using Newtonsoft.Json;
using Severex.RemoteConfig;

namespace Client.Core
{
    [Serializable]
    public class Reward
    {
        [JsonProperty("t")] public int CurrencyType { get; }
        [JsonProperty("c")] public int Count { get; }

        public Reward(int currencyType, int count)
        {
            CurrencyType = currencyType;
            Count = count;
        }
    }
}