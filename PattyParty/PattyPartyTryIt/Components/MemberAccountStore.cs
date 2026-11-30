using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Hosting;
using System.Xml.Linq;
using PattyCrypto;

namespace PattyPartyTryIt.Components
{
    /// <summary>
    /// MEMBER ACCOUNT STORE, developed by Dennis Gibson for CSE 445 Assignment 6.
    ///
    /// Adds the "modify" operations on App_Data/Member.xml that the Member page needs, on top of
    /// Aarav's signup (write) and login (read):
    ///   - ChangePassword: checks the current password and replaces the stored hash
    ///   - AddOrder:       appends an order placed on the Member page to the member's history
    ///   - GetOrderIds:    reads the member's order history back
    ///
    /// Uses the same file format as Aarav's Signup and Login pages, extended with Order children:
    ///   &lt;Members&gt;
    ///     &lt;Member username="sunny" passwordHash="salt:hash"&gt;
    ///       &lt;Order id="PP-1001" placed="2026-11-24 15:30" /&gt;
    ///     &lt;/Member&gt;
    ///   &lt;/Members&gt;
    /// The extra Order elements do not affect signup or login, which only read the attributes.
    ///
    /// Passwords are hashed with the PattyCrypto DLL (salted SHA-256), never stored in clear text.
    /// </summary>
    public class MemberAccountStore
    {
        /// <summary>Shortest new password accepted by ChangePassword.</summary>
        public const int MinPasswordLength = 6;

        /// <summary>One lock for all changes to Member.xml from this class.</summary>
        private static readonly object FileLock = new object();

        private readonly string filePath;

        /// <summary>Creates a store for the given Member.xml path.</summary>
        /// <param name="filePath">Full path to Member.xml.</param>
        public MemberAccountStore(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) throw new ArgumentNullException("filePath");
            this.filePath = filePath;
        }

        /// <summary>Store for the web application's ~/App_Data/Member.xml.</summary>
        public static MemberAccountStore ForApp()
        {
            string path = HostingEnvironment.MapPath("~/App_Data/Member.xml")
                          ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Member.xml");
            return new MemberAccountStore(path);
        }

        /// <summary>True if Member.xml has an account with this username (case-insensitive).</summary>
        public bool Exists(string username)
        {
            lock (FileLock)
            {
                return FindMember(LoadDocument(), username) != null;
            }
        }

        /// <summary>
        /// Changes a member's password (self-service, from the Member page).
        /// </summary>
        /// <param name="username">Logged-in member.</param>
        /// <param name="currentPassword">Password the member has now.</param>
        /// <param name="newPassword">New password.</param>
        /// <returns>null on success, otherwise a message explaining what is wrong.</returns>
        public string ChangePassword(string username, string currentPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < MinPasswordLength)
            {
                return "The new password must be at least " + MinPasswordLength + " characters long.";
            }
            if (newPassword == currentPassword)
            {
                return "The new password must be different from the current one.";
            }

            // Hash outside the lock: it is the slow part and needs no file access.
            string newHash = PasswordHasher.HashPassword(newPassword);

            lock (FileLock)
            {
                XDocument doc = LoadDocument();
                XElement member = FindMember(doc, username);
                if (member == null)
                {
                    return "Member account not found.";
                }
                if (!PasswordHasher.VerifyPassword(currentPassword ?? "", (string)member.Attribute("passwordHash")))
                {
                    return "The current password is not correct.";
                }

                member.SetAttributeValue("passwordHash", newHash);
                doc.Save(filePath);
            }
            return null;
        }

        /// <summary>
        /// Adds an order id to the member's history.
        /// </summary>
        /// <param name="username">Logged-in member.</param>
        /// <param name="orderId">Order id returned by OrderService.PlaceOrder.</param>
        /// <returns>True if the member was found and the file was updated.</returns>
        public bool AddOrder(string username, string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
            {
                return false;
            }

            lock (FileLock)
            {
                XDocument doc = LoadDocument();
                XElement member = FindMember(doc, username);
                if (member == null)
                {
                    return false;
                }

                member.Add(new XElement("Order",
                    new XAttribute("id", orderId.Trim()),
                    new XAttribute("placed", DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))));
                doc.Save(filePath);
                return true;
            }
        }

        /// <summary>Returns the member's order ids, newest first (empty list if none).</summary>
        public List<string> GetOrderIds(string username)
        {
            lock (FileLock)
            {
                XElement member = FindMember(LoadDocument(), username);
                if (member == null)
                {
                    return new List<string>();
                }
                return member.Elements("Order")
                    .Select(o => (string)o.Attribute("id"))
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Reverse()
                    .ToList();
            }
        }

        /// <summary>Loads Member.xml, or an empty document if it does not exist yet.</summary>
        private XDocument LoadDocument()
        {
            if (!File.Exists(filePath))
            {
                return new XDocument(new XElement("Members"));
            }

            XDocument doc = XDocument.Load(filePath);
            if (doc.Root == null || doc.Root.Name != "Members")
            {
                throw new InvalidDataException("Member.xml must contain a Members root element.");
            }
            return doc;
        }

        /// <summary>Finds a Member element by its username attribute, ignoring upper/lower case.</summary>
        private static XElement FindMember(XDocument doc, string username)
        {
            string name = (username ?? "").Trim();
            return doc.Root.Elements("Member").FirstOrDefault(m =>
                string.Equals((string)m.Attribute("username"), name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
