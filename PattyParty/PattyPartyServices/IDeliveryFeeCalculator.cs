using System.Runtime.Serialization;
using System.ServiceModel;

namespace PattyPartyServices
{
    /// <summary>
    /// Contract for calculating Patty Party delivery fees.
    /// </summary>
    [ServiceContract(Namespace = ServiceCommon.ContractNamespace)]
    public interface IDeliveryFeeCalculator
    {
        /// <summary>
        /// Calculates the delivery fee using the order subtotal
        /// and delivery distance.
        /// </summary>
        /// <param name="orderSubtotal">Order subtotal in dollars.</param>
        /// <param name="distanceMiles">Delivery distance in miles.</param>
        /// <returns>Delivery availability, fee and message.</returns>
        [OperationContract]
        DeliveryFeeResult CalculateDeliveryFee(
            decimal orderSubtotal,
            decimal distanceMiles);
    }

    /// <summary>
    /// Contains the delivery fee calculation result.
    /// </summary>
    [DataContract(Namespace = ServiceCommon.ContractNamespace)]
    public class DeliveryFeeResult
    {
        [DataMember]
        public bool IsAvailable { get; set; }

        [DataMember]
        public decimal Fee { get; set; }

        [DataMember]
        public string Message { get; set; }
    }
}
