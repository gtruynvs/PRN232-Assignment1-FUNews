using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;

namespace FUNews.RpWeb.Services
{
    public class AuthData
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public bool IsAuthenticated { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class CookieAuthenticationService
    {
        private readonly IDataProtector _protector;
        private const string CookieName = "FUNews.Auth";
        private const int CookieExpirationHours = 8;

        public CookieAuthenticationService(IDataProtectionProvider dataProtectionProvider)
        {
            _protector = dataProtectionProvider.CreateProtector("FUNews.Auth");
        }

        public void SetAuthenticationCookie(HttpContext context, string userId, string userName, string userRole)
        {
            var authData = new AuthData
            {
                UserId = userId,
                UserName = userName,
                UserRole = userRole,
                IsAuthenticated = true,
                ExpiresAt = DateTime.UtcNow.AddHours(CookieExpirationHours)
            };

            var json = JsonSerializer.Serialize(authData);
            var encryptedData = _protector.Protect(json);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false, // Set to true in production with HTTPS
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(CookieExpirationHours)
            };

            context.Response.Cookies.Append(CookieName, encryptedData, cookieOptions);
        }

        public void ClearAuthenticationCookie(HttpContext context)
        {
            context.Response.Cookies.Delete(CookieName);
        }

        public bool IsAuthenticated(HttpContext context)
        {
            return GetAuthData(context)?.IsAuthenticated == true;
        }

        public string? GetUserId(HttpContext context)
        {
            return GetAuthData(context)?.UserId;
        }

        public string? GetUserName(HttpContext context)
        {
            return GetAuthData(context)?.UserName;
        }

        public string? GetUserRole(HttpContext context)
        {
            return GetAuthData(context)?.UserRole;
        }

        private AuthData? GetAuthData(HttpContext context)
        {
            try
            {
                if (!context.Request.Cookies.TryGetValue(CookieName, out var encryptedData))
                    return null;

                var decryptedData = _protector.Unprotect(encryptedData);
                var authData = JsonSerializer.Deserialize<AuthData>(decryptedData);

                // Check if cookie has expired
                if (authData?.ExpiresAt < DateTime.UtcNow)
                {
                    ClearAuthenticationCookie(context);
                    return null;
                }

                return authData;
            }
            catch
            {
                // If decryption fails, clear the cookie
                ClearAuthenticationCookie(context);
                return null;
            }
        }
    }
}
