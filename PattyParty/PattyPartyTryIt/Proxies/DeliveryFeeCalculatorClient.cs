using System.Configuration;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace PattyPartyTryIt.Proxies
{
    /// <summary>
    /// Client-side copy of the DeliveryFeeCalculator service contract (Ruchita Basavaraj Alur).
    /// The namespace must match the service's contract namespace (ServiceCommon.ContractNamespace).
    /// </summary>
    [ServiceContract(Namespace = "http://pattyparty.local/services", Name = "IDeliveryFeeCalculator")]
    public interface IDeliveryFeeCalculatorProxy
    {
        /// <summary>Calculates delivery availability and fee from the order subtotal and distance.</summary>
        [OperationContract]
        DeliveryFeeResult CalculateDeliveryFee(decimal orderSubtotal, decimal distanceMiles);
    }

    /// <summary>Result returned by CalculateDeliveryFee.</summary>
    [DataContract(Namespace = "http://pattyparty.local/services")]
    public class DeliveryFeeResult
    {
        /// <summary>True if the order can be delivered.</summary>
        [DataMember]
        public bool IsAvailable { get; set; }

        /// <summary>Delivery fee in dollars (0 when free or unavailable).</summary>
        [DataMember]
        public decimal Fee { get; set; }

        /// <summary>Explanation shown to the customer.</summary>
        [DataMember]
        public string Message { get; set; }
    }

    /// <summary>
    /// WCF proxy for DeliveryFeeCalculator.svc. The service address is read from the
    /// "DeliveryFeeCalculatorUrl" appSetting in Web.config.
    /// </summary>
    public class DeliveryFeeCalculatorClient : ClientBase<IDeliveryFeeCalculatorProxy>, IDeliveryFeeCalculatorProxy
    {
        /// <summary>Creates the proxy using a basic HTTP binding and the configured service URL.</summary>
        public DeliveryFeeCalculatorClient()
            : base(new BasicHttpBinding(),
                   new EndpointAddress(ConfigurationManager.AppSettings["DeliveryFeeCalculatorUrl"]))
        {
        }

        /// <summary>Calls CalculateDeliveryFee on the remote service.</summary>
        public DeliveryFeeResult CalculateDeliveryFee(decimal orderSubtotal, decimal distanceMiles)
        {
            return Channel.CalculateDeliveryFee(orderSubtotal, distanceMiles);
        }
    }
}
