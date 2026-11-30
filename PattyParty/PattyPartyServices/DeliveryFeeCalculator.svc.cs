using System;
using System.ServiceModel;

namespace PattyPartyServices
{
    /// <summary>
    /// Implements the Patty Party Delivery Fee Calculator.
    /// Assignment 5 - Ruchita Alur.
    /// </summary>
    public class DeliveryFeeCalculator : IDeliveryFeeCalculator
    {
        /// <summary>
        /// Calculates delivery charges based on distance and subtotal.
        /// </summary>
        public DeliveryFeeResult CalculateDeliveryFee(
            decimal orderSubtotal,
            decimal distanceMiles)
        {
            DeliveryFeeResult result = new DeliveryFeeResult();

            // Validate input
            if (orderSubtotal < 0 || distanceMiles < 0)
            {
                result.IsAvailable = false;
                result.Fee = 0;
                result.Message = "Invalid input. Subtotal and distance cannot be negative.";
                return result;
            }

            // Orders above $40 qualify for free delivery.
            if (orderSubtotal > 40)
            {
                result.IsAvailable = true;
                result.Fee = 0;
                result.Message = "Congratulations! Your order qualifies for free delivery.";
                return result;
            }

            // Delivery distance rules
            if (distanceMiles <= 3)
            {
                result.Fee = 2.00m;
            }
            else if (distanceMiles <= 5)
            {
                result.Fee = 4.00m;
            }
            else if (distanceMiles <= 8)
            {
                result.Fee = 6.00m;
            }
            else
            {
                result.IsAvailable = false;
                result.Fee = 0;
                result.Message = "Sorry, delivery is unavailable beyond 8 miles.";
                return result;
            }

            result.IsAvailable = true;
            result.Message = "Delivery is available. Your delivery fee has been calculated.";

            return result;
        }
    }
}
