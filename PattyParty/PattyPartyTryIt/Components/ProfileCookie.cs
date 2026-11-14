using System;
using System.Globalization;
using System.Web;

namespace PattyPartyTryIt.Components
{
    /// <summary>
    /// Profile data that Patty Party remembers in the browser between visits.
    /// </summary>
    public class UserProfile
    {
        /// <summary>Customer's display name, used for the greeting and to prefill orders.</summary>
        public string Name { get; set; }

        /// <summary>Customer's favorite menu item, shown on the Default page.</summary>
        public string FavoriteItem { get; set; }

        /// <summary>Id of the customer's open OrderService cart, so the cart survives closing the browser.</summary>
        public string CartId { get; set; }

        /// <summary>Time the profile was last saved (server local time, "yyyy-MM-dd HH:mm").</summary>
        public string LastSaved { get; set; }
    }

    /// <summary>
    /// LOCAL COMPONENT (Cookie / state management), developed by Dennis Gibson for CSE 445 Assignment 5.
    ///
    /// Stores a small user profile in one persistent HTTP cookie named "PattyPartyProfile" with
    /// sub-keys Name, Fav, Cart and Saved. The cookie lasts 30 days and is HttpOnly, so page
    /// scripts cannot read it. Values are URL-encoded on write and decoded on read, because
    /// ASP.NET does not encode cookie sub-keys by itself and characters like ';' or '&amp;' would
    /// otherwise break the cookie.
    ///
    /// The cookie only holds non-sensitive preferences. Passwords are never stored here.
    ///
    /// Used by: Default.aspx greeting, the cookie TryIt section, and the OrderService TryIt
    /// (CreateCart saves the new cart id, and the cart id and customer name are prefilled on the next visit).
    /// </summary>
    public static class ProfileCookie
    {
        /// <summary>Name of the cookie in the browser.</summary>
        public const string CookieName = "PattyPartyProfile";

        /// <summary>How long the browser keeps the cookie.</summary>
        private static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

        /// <summary>Longest name or favorite item kept, so the cookie stays far below the 4 KB limit.</summary>
        private const int MaxValueLength = 60;

        /// <summary>
        /// Writes the profile to the browser as a persistent cookie.
        /// </summary>
        /// <param name="response">Current HTTP response.</param>
        /// <param name="profile">Profile to save. Empty fields are saved as empty strings.</param>
        /// <returns>The profile exactly as it was saved (trimmed and time-stamped).</returns>
        public static UserProfile Save(HttpResponse response, UserProfile profile)
        {
            if (response == null) throw new ArgumentNullException("response");
            if (profile == null) throw new ArgumentNullException("profile");

            // Clean the values before saving them.
            var saved = new UserProfile
            {
                Name = Clean(profile.Name),
                FavoriteItem = Clean(profile.FavoriteItem),
                CartId = Clean(profile.CartId),
                LastSaved = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
            };

            // One cookie with several sub-keys keeps the browser's cookie count low.
            var cookie = new HttpCookie(CookieName);
            cookie.Values["Name"] = HttpUtility.UrlEncode(saved.Name);
            cookie.Values["Fav"] = HttpUtility.UrlEncode(saved.FavoriteItem);
            cookie.Values["Cart"] = HttpUtility.UrlEncode(saved.CartId);
            cookie.Values["Saved"] = HttpUtility.UrlEncode(saved.LastSaved);
            cookie.Expires = DateTime.Now.Add(Lifetime); // persistent: survives closing the browser
            cookie.HttpOnly = true;                      // not readable from JavaScript
            cookie.Path = "/";

            // Set replaces any cookie with the same name already added to this response.
            response.Cookies.Set(cookie);
            return saved;
        }

        /// <summary>
        /// Reads the profile cookie sent by the browser.
        /// </summary>
        /// <param name="request">Current HTTP request.</param>
        /// <returns>The saved profile, or null if the browser has no profile cookie.</returns>
        public static UserProfile Load(HttpRequest request)
        {
            if (request == null) throw new ArgumentNullException("request");

            // Read from the Request (what the browser sent). Reading Response.Cookies[name] instead
            // would silently create a new empty cookie.
            HttpCookie cookie = request.Cookies[CookieName];
            if (cookie == null)
            {
                return null;
            }

            return new UserProfile
            {
                Name = Decode(cookie.Values["Name"]),
                FavoriteItem = Decode(cookie.Values["Fav"]),
                CartId = Decode(cookie.Values["Cart"]),
                LastSaved = Decode(cookie.Values["Saved"])
            };
        }

        /// <summary>
        /// Updates only the cart id and keeps the rest of the profile. Called after CreateCart.
        /// </summary>
        /// <param name="request">Current HTTP request (to read the existing profile).</param>
        /// <param name="response">Current HTTP response (to write the updated cookie).</param>
        /// <param name="cartId">New cart id from the OrderService.</param>
        /// <returns>The updated profile.</returns>
        public static UserProfile SaveCartId(HttpRequest request, HttpResponse response, string cartId)
        {
            UserProfile profile = Load(request) ?? new UserProfile();
            profile.CartId = cartId;
            return Save(response, profile);
        }

        /// <summary>
        /// Deletes the profile cookie by sending an already-expired copy to the browser.
        /// </summary>
        /// <param name="response">Current HTTP response.</param>
        public static void Clear(HttpResponse response)
        {
            if (response == null) throw new ArgumentNullException("response");

            var expired = new HttpCookie(CookieName)
            {
                Expires = DateTime.Now.AddDays(-1), // a date in the past tells the browser to delete it
                HttpOnly = true,
                Path = "/"
            };
            response.Cookies.Set(expired);
        }

        /// <summary>Trims a value, turns null into "", and cuts it to MaxValueLength characters.</summary>
        private static string Clean(string value)
        {
            string trimmed = (value ?? "").Trim();
            return trimmed.Length > MaxValueLength ? trimmed.Substring(0, MaxValueLength) : trimmed;
        }

        /// <summary>URL-decodes a sub-key value, treating a missing value as "".</summary>
        private static string Decode(string value)
        {
            return string.IsNullOrEmpty(value) ? "" : HttpUtility.UrlDecode(value);
        }
    }
}
