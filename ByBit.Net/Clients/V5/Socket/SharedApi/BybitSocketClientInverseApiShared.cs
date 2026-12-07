using Bybit.Net.Enums;
using Bybit.Net.Interfaces.Clients.V5;
using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bybit.Net.Clients.V5
{
    internal partial class BybitSocketClientInverseSharedApi :
        SharedApiBase,
        IBybitSocketClientInverseApiShared,
        IBybitSocketClientInverseSharedApi
    {
        private readonly BybitSocketClientInverseApi _api;

        private const string _topicId = "BybitFutures";
        private const string _exchangeName = "Bybit";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(BybitExchange.Metadata, this);

        public BybitSocketClientInverseSharedApi(BybitSocketClientInverseApi api)
            : base(
                  SharedTransport.Socket,
                  api,
                  [TradingMode.DeliveryInverse, TradingMode.PerpetualInverse],
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
                SubscribeTickerOptions,
                SubscribeTradeOptions,
                SubscribeBookTickerOptions,
                SubscribeKlineOptions,
                SubscribeIncrementalOrderBookOptions
                );
        }

        /// <inheritdoc />
        public Task UnsubscribeAllAsync() => _api.UnsubscribeAllAsync();
    }
}
