using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dorgham_GYM.Helpers
{
    /// <summary>
    /// Session helper extension methods for MVC user authentication
    /// </summary>
    public static class SessionHelper
    {
        private const string UserIdKey = "UserId";
        private const string UserNameKey = "UserName";
        private const string EmailKey = "Email";

        /// <summary>
        /// Sets user session data when user logs in
        /// </summary>
        public static void SetUserSession(this ISession session, int userId, string userName, string email)
        {
            session.SetInt32(UserIdKey, userId);
            session.SetString(UserNameKey, userName);
            session.SetString(EmailKey, email);
        }

        /// <summary>
        /// Gets the current user ID from session
        /// </summary>
        public static int? GetUserId(this ISession session)
        {
            return session.GetInt32(UserIdKey);
        }

        /// <summary>
        /// Gets the current username from session
        /// </summary>
        public static string GetUserName(this ISession session)
        {
            return session.GetString(UserNameKey) ?? string.Empty;
        }

        /// <summary>
        /// Gets the current user email from session
        /// </summary>
        public static string GetEmail(this ISession session)
        {
            return session.GetString(EmailKey) ?? string.Empty;
        }

        /// <summary>
        /// Checks if user is logged in
        /// </summary>
        public static bool IsUserLoggedIn(this ISession session)
        {
            return session.GetInt32(UserIdKey).HasValue;
        }

        /// <summary>
        /// Clears all user session data on logout
        /// </summary>
        public static void ClearUserSession(this ISession session)
        {
            session.Remove(UserIdKey);
            session.Remove(UserNameKey);
            session.Remove(EmailKey);
        }
    }
}
