using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

namespace PattyPartyServices
{
    /// <summary>
    /// Implementation of the RESTful Weather5day service.
    ///
    /// This service composes two free public REST APIs (no API keys needed) and processes
    /// their data before returning it:
    ///   1. Zippopotam.us   zip code -> latitude, longitude, city, state
    ///        http://api.zippopotam.us/us/{zip}
    ///   2. National Weather Service (api.weather.gov)
    ///        /points/{lat},{lon}  -> link to the forecast for that 2.5 km grid square
    ///        forecast link        -> 12-hour periods (day / night) for about 7 days
    /// The 12-hour periods are paired into days (daytime high + following night low),
    /// trimmed to 5 days, and each day gets a delivery outlook for the ordering workflow.
    /// </summary>
    public class WeatherService : IWeatherService
    {
        /// <summary>The NWS API requires every caller to identify itself with a User-Agent.</summary>
        private const string UserAgent = "PattyPartyServices/1.0 (CSE445 student project)";

        /// <summary>Number of days returned to the client.</summary>
        private const int DaysToReturn = 5;

        /// <summary>
        /// Service operation: 5-day forecast with delivery outlook for a zip code.
        /// </summary>
        /// <param name="zipcode">5-digit U.S. zip code.</param>
        /// <returns>Up to 5 forecast strings, or a single "Error: ..." string.</returns>
        public string[] Weather5day(string zipcode)
        {
            zipcode = (zipcode ?? "").Trim();
            if (!Regex.IsMatch(zipcode, @"^\d{5}$"))
            {
                return new[] { "Error: please enter a 5-digit U.S. zip code." };
            }

            // api.weather.gov only accepts TLS 1.2 or newer; older .NET defaults may not include it.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            try
            {
                // Step 1: zip code -> coordinates and place name.
                double latitude, longitude;
                string placeName;
                if (!LookupZip(zipcode, out latitude, out longitude, out placeName))
                {
                    return new[] { "Error: zip code " + zipcode + " was not found." };
                }

                // Step 2: coordinates -> NWS forecast URL.
                string pointsUrl = string.Format(CultureInfo.InvariantCulture,
                    "https://api.weather.gov/points/{0:0.####},{1:0.####}", latitude, longitude);
                var points = GetJson(pointsUrl);
                var pointProps = AsDict(Get(points, "properties"));
                string forecastUrl = AsString(Get(pointProps, "forecast"));
                if (string.IsNullOrEmpty(forecastUrl))
                {
                    return new[] { "Error: the National Weather Service has no forecast for this location." };
                }

                // Step 3: download the forecast and turn the periods into daily summaries.
                var forecast = GetJson(forecastUrl);
                List<string> days = BuildDailyForecast(forecast, placeName, DaysToReturn);
                if (days.Count == 0)
                {
                    return new[] { "Error: the forecast returned no data. Please try again." };
                }
                return days.ToArray();
            }
            catch (WebException ex)
            {
                return new[] { "Error: a weather data source could not be reached (" + ex.Message + ")." };
            }
            catch (Exception ex)
            {
                return new[] { "Error: " + ex.Message };
            }
        }

        /// <summary>
        /// Calls Zippopotam.us to convert a zip code to coordinates and a "City, ST" label.
        /// </summary>
        /// <returns>False if the zip code does not exist (the API returns 404).</returns>
        private static bool LookupZip(string zipcode, out double latitude, out double longitude, out string placeName)
        {
            latitude = 0;
            longitude = 0;
            placeName = zipcode;

            Dictionary<string, object> json;
            try
            {
                json = GetJson("http://api.zippopotam.us/us/" + zipcode);
            }
            catch (WebException ex)
            {
                var response = ex.Response as HttpWebResponse;
                if (response != null && response.StatusCode == HttpStatusCode.NotFound)
                {
                    return false; // unknown zip code
                }
                throw;
            }

            object[] places = Get(json, "places") as object[];
            if (places == null || places.Length == 0)
            {
                return false;
            }

            var place = AsDict(places[0]);
            latitude = double.Parse(AsString(Get(place, "latitude")), CultureInfo.InvariantCulture);
            longitude = double.Parse(AsString(Get(place, "longitude")), CultureInfo.InvariantCulture);
            placeName = AsString(Get(place, "place name")) + ", " + AsString(Get(place, "state abbreviation"));
            return true;
        }

        /// <summary>
        /// Pairs NWS 12-hour periods into days. Each daytime period becomes one day and takes its
        /// low temperature from the night period right after it. A leading "Tonight" period is
        /// skipped so every returned line is a full day.
        /// Public and static so it can be tested without calling the network.
        /// </summary>
        /// <param name="forecastJson">Parsed JSON from the NWS forecast URL.</param>
        /// <param name="placeName">Label such as "Tempe, AZ".</param>
        /// <param name="maxDays">Maximum number of days to return.</param>
        /// <returns>One formatted string per day.</returns>
        public static List<string> BuildDailyForecast(Dictionary<string, object> forecastJson, string placeName, int maxDays)
        {
            var result = new List<string>();
            var props = AsDict(Get(forecastJson, "properties"));
            object[] periods = Get(props, "periods") as object[];
            if (periods == null)
            {
                return result;
            }

            for (int i = 0; i < periods.Length && result.Count < maxDays; i++)
            {
                var day = AsDict(periods[i]);
                if (!AsBool(Get(day, "isDaytime")))
                {
                    continue; // night periods are only used as the low for the previous day
                }

                string name = AsString(Get(day, "name"));
                int high = AsInt(Get(day, "temperature"));
                string unit = AsString(Get(day, "temperatureUnit"));
                string sky = AsString(Get(day, "shortForecast"));
                string wind = AsString(Get(day, "windSpeed"));
                int rainChance = AsInt(Get(AsDict(Get(day, "probabilityOfPrecipitation")), "value"));

                // Low temperature from the following night period, if there is one.
                string lowText = "";
                if (i + 1 < periods.Length)
                {
                    var night = AsDict(periods[i + 1]);
                    if (!AsBool(Get(night, "isDaytime")))
                    {
                        lowText = " / Low " + AsInt(Get(night, "temperature")) + "°" + unit;
                        rainChance = Math.Max(rainChance, AsInt(Get(AsDict(Get(night, "probabilityOfPrecipitation")), "value")));
                    }
                }

                string outlook = DeliveryOutlook(sky, high, unit, rainChance);
                result.Add(string.Format("[{0}] {1}: High {2}°{3}{4}, {5}, wind {6}, rain {7}%. Delivery outlook: {8}",
                    placeName, name, high, unit, lowText, sky, wind, rainChance, outlook));
            }
            return result;
        }

        /// <summary>
        /// Business rule used by Patty Party: classify a day's weather for delivery planning.
        /// </summary>
        /// <param name="shortForecast">NWS short forecast, e.g. "Chance Showers And Thunderstorms".</param>
        /// <param name="high">High temperature.</param>
        /// <param name="unit">"F" or "C".</param>
        /// <param name="rainChance">Highest chance of precipitation for the day, 0-100.</param>
        /// <returns>Short delivery outlook text.</returns>
        public static string DeliveryOutlook(string shortForecast, int high, string unit, int rainChance)
        {
            string sky = (shortForecast ?? "").ToLowerInvariant();
            int highF = unit == "C" ? (int)Math.Round(high * 9.0 / 5.0 + 32) : high;

            string[] severe = { "thunder", "storm", "snow", "ice", "sleet", "blizzard", "dust", "haboob", "flood", "hurricane" };
            foreach (string word in severe)
            {
                if (sky.Contains(word))
                {
                    return "Possible delays (severe weather)";
                }
            }
            if (rainChance >= 50 || sky.Contains("rain") || sky.Contains("shower"))
            {
                return "Minor delays possible (rain)";
            }
            if (highF >= 110)
            {
                return "Extreme heat, orders sent in insulated bags";
            }
            return "Normal";
        }

        /// <summary>
        /// Sends an HTTP GET request and parses the JSON response into nested dictionaries/arrays.
        /// </summary>
        /// <param name="url">Absolute URL to call.</param>
        /// <returns>Top-level JSON object.</returns>
        private static Dictionary<string, object> GetJson(string url)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.UserAgent = UserAgent;
            request.Accept = "application/geo+json, application/json";
            request.Timeout = 20000;

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                string text = reader.ReadToEnd();
                var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                return AsDict(serializer.DeserializeObject(text));
            }
        }

        // ---- Small helpers for reading the loosely typed JSON returned by JavaScriptSerializer ----

        /// <summary>Returns the value for a key, or null if the object or key is missing.</summary>
        private static object Get(Dictionary<string, object> obj, string key)
        {
            object value;
            return obj != null && obj.TryGetValue(key, out value) ? value : null;
        }

        /// <summary>Casts a JSON value to an object (dictionary), or null.</summary>
        private static Dictionary<string, object> AsDict(object value)
        {
            return value as Dictionary<string, object>;
        }

        /// <summary>Converts a JSON value to a string ("" for null).</summary>
        private static string AsString(object value)
        {
            return value == null ? "" : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        /// <summary>Converts a JSON number to an int (0 for null).</summary>
        private static int AsInt(object value)
        {
            return value == null ? 0 : (int)Math.Round(Convert.ToDouble(value, CultureInfo.InvariantCulture));
        }

        /// <summary>Converts a JSON boolean (false for null).</summary>
        private static bool AsBool(object value)
        {
            return value is bool && (bool)value;
        }
    }
}
