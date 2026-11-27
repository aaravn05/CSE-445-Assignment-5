using System;
using System.Web;

namespace PattyPartyTryIt
{
    /// <summary>
    /// Handles application-level and session-level events
    /// for the Patty Party web application.
    /// Assignment 5 - Ruchita Alur.
    /// </summary>
    public class Global : HttpApplication
    {
        /// <summary>
        /// Runs once when the Patty Party application starts.
        /// Stores the application startup time and initializes
        /// the total session counter.
        /// </summary>
        protected void Application_Start(object sender, EventArgs e)
        {
            Application["ApplicationStartTime"] = DateTime.Now;
            Application["TotalSessions"] = 0;
        }

        /// <summary>
        /// Runs whenever a new user session begins.
        /// Updates the total number of sessions safely.
        /// </summary>
        protected void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();

            try
            {
                int totalSessions = Convert.ToInt32(
                    Application["TotalSessions"]);

                Application["TotalSessions"] = totalSessions + 1;
            }
            finally
            {
                Application.UnLock();
            }
        }
    }
}
