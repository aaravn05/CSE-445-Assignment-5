using System.Configuration;
using System.ServiceModel;
using System.Runtime.Serialization;

namespace PattyPartyTryIt.Proxies
{
    [ServiceContract(
        Namespace = "http://pattyparty.local/services")]
    public interface IDeliveryFeeCalculatorProxy
    {
        [OperationContract]
        DeliveryFeeResult CalculateDeliveryFee(
            decimal orderSubtotal,
            decimal distanceMiles);
    }

    [DataContract(
        Namespace = "http://pattyparty.local/services")]
    public class DeliveryFeeResult
    {
        [DataMember]
        public bool IsAvailable { get; set; }

        [DataMember]
        public decimal Fee { get; set; }

        [DataMember]
        public string Message { get; set; }
    }

    public class DeliveryFeeCalculatorClient :
        ClientBase<IDeliveryFeeCalculatorProxy>,
        IDeliveryFeeCalculatorProxy
    {
        public DeliveryFeeCalculatorClient()
            : base(
                new BasicHttpBinding(),
                new EndpointAddress(
                    ConfigurationManager.AppSettings[
                        "DeliveryFeeCalculatorUrl"]))
        {
        }

        public DeliveryFeeResult CalculateDeliveryFee(
            decimal orderSubtotal,
            decimal distanceMiles)
        {
            return Channel.CalculateDeliveryFee(
                orderSubtotal, distanceMiles);
        }
    }
}
