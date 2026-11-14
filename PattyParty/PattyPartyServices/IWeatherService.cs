using System.ServiceModel;
using System.ServiceModel.Web;

namespace PattyPartyServices
{
    /// <summary>
    /// REQUIRED SERVICE (RESTful): Weather5day, Service 15 from the List of Required Services.
    /// Returns a 5-day forecast for a U.S. zip code, plus a delivery outlook that Patty Party's
    /// ordering workflow can use to warn customers about weather delays.
    ///
    /// REST call format (HTTP GET, JSON response):
    ///   http://localhost:50501/WeatherService.svc/Weather5day?zipcode=85281
    /// A help page listing the REST operations is at:
    ///   http://localhost:50501/WeatherService.svc/help
    /// </summary>
    [ServiceContract(Namespace = ServiceCommon.ContractNamespace)]
    public interface IWeatherService
    {
        /// <summary>
        /// Gets the 5-day forecast for a zip code.
        /// </summary>
        /// <param name="zipcode">5-digit U.S. zip code.</param>
        /// <returns>
        /// JSON array of up to 5 strings, one per day, e.g.
        /// "[Tempe, AZ] Saturday: High 92°F / Low 68°F, Sunny, wind 5 mph, rain 0%. Delivery outlook: Normal".
        /// On failure the array has one element that starts with "Error:".
        /// </returns>
        [OperationContract]
        [WebGet(UriTemplate = "Weather5day?zipcode={zipcode}",
                ResponseFormat = WebMessageFormat.Json,
                BodyStyle = WebMessageBodyStyle.Bare)]
        string[] Weather5day(string zipcode);
    }
}
