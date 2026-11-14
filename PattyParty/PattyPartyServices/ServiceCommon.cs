using System;
using System.IO;
using System.Web.Hosting;

namespace PattyPartyServices
{
    /// <summary>
    /// Shared constants and helpers used by every Patty Party service.
    /// </summary>
    public static class ServiceCommon
    {
        /// <summary>
        /// XML namespace used by all service contracts and data contracts.
        /// The TryIt client uses the exact same value so its hand-written proxies
        /// match the WSDL that these services publish.
        /// </summary>
        public const string ContractNamespace = "http://pattyparty.local/services";

        /// <summary>
        /// Resolves the full path of a file stored in the App_Data folder (the data management layer).
        /// </summary>
        /// <param name="fileName">File name only, for example "menu.xml".</param>
        /// <returns>Absolute path to the file inside App_Data.</returns>
        public static string DataFile(string fileName)
        {
            // When hosted in IIS / IIS Express, MapPath gives the physical App_Data path.
            string hosted = HostingEnvironment.MapPath("~/App_Data/" + fileName);
            if (!string.IsNullOrEmpty(hosted))
            {
                return hosted;
            }

            // Fallback for running the classes outside of IIS (for example from a unit test).
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", fileName);
        }
    }
}
