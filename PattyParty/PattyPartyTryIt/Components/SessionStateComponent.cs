
using System;
using System.Web.SessionState;

namespace PattyPartyTryIt.Components
{
    /// <summary>
    /// Manages session information for Patty Party.
    /// Assignment 5 - Ruchita Alur.
    /// </summary>
    public static class SessionStateComponent
    {
        /// <summary>
        /// Saves the last viewed menu item in the user's session.
        /// </summary>
        public static void SaveLastViewedItem(
            HttpSessionState session, string itemName)
        {
            if (session == null)
                throw new ArgumentNullException("session");

            if (string.IsNullOrWhiteSpace(itemName))
                throw new ArgumentException("Menu item cannot be empty.");

            session["LastViewedMenuItem"] = itemName;
        }

        /// <summary>
        /// Retrieves the last viewed menu item.
        /// </summary>
        public static string GetLastViewedItem(
            HttpSessionState session)
        {
            if (session == null)
                throw new ArgumentNullException("session");

            return Convert.ToString(session["LastViewedMenuItem"]);
        }

        /// <summary>
        /// Clears the saved menu item from the session.
        /// </summary>
        public static void ClearLastViewedItem(
            HttpSessionState session)
        {
            if (session == null)
                throw new ArgumentNullException("session");

            session.Remove("LastViewedMenuItem");
        }
    }
}
