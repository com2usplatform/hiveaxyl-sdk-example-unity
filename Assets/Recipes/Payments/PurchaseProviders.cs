// Copyright (c) Com2uS Platform Corp. All rights reserved.

using Hive.Axyl.Payments;

namespace Hive.Axyl.Samples.Recipes
{
    /// <summary>
    /// Maps purchase markets to SDK request provider values.
    /// </summary>
    internal static class PurchaseProviders
    {
        internal static ProviderId ToProviderId(PurchaseMarket market)
        {
            switch (market)
            {
                case PurchaseMarket.Google: return ProviderId.Google;
                case PurchaseMarket.Apple: return ProviderId.Apple;
                case PurchaseMarket.Pg: return ProviderId.Pg;
                default: return ProviderId.Steam;
            }
        }
    }
}
