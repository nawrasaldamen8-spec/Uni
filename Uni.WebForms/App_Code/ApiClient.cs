using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace Uni.WebForms
{
    public static class ApiClient
    {
        private const string CookieSessionKey = "ApiAuthCookie";
        private const string UserSessionKey = "CurrentUser";
        private static readonly HttpClient Http = new HttpClient();
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        private static string BaseUrl =>
            (ConfigurationManager.AppSettings["ApiBaseUrl"] ?? "http://localhost:5087/api").TrimEnd('/');

        public static AuthUser CurrentUser
        {
            get => HttpContext.Current?.Session?[UserSessionKey] as AuthUser;
            set
            {
                if (HttpContext.Current?.Session != null)
                    HttpContext.Current.Session[UserSessionKey] = value;
            }
        }

        public static void ClearSession()
        {
            HttpContext.Current?.Session?.Remove(CookieSessionKey);
            HttpContext.Current?.Session?.Remove(UserSessionKey);
        }

        public static ApiResult<T> Get<T>(string path) => Send<T>(HttpMethod.Get, path, null);
        public static ApiResult<T> Post<T>(string path, object body = null) => Send<T>(HttpMethod.Post, path, body);
        public static ApiResult<object> Put(string path, object body = null) => Send<object>(HttpMethod.Put, path, body);
        public static ApiResult<object> Delete(string path) => Send<object>(HttpMethod.Delete, path, null);

        private static ApiResult<T> Send<T>(HttpMethod method, string path, object body)
        {
            using (var request = new HttpRequestMessage(method, BaseUrl + path))
            {
                var cookie = HttpContext.Current?.Session?[CookieSessionKey] as string;
                if (!string.IsNullOrEmpty(cookie))
                    request.Headers.Add("Cookie", cookie);

                if (body != null)
                {
                    var payload = Json.Serialize(body);
                    request.Content = new StringContent(payload, Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response;
                try
                {
                    response = Http.SendAsync(request).GetAwaiter().GetResult();
                }
                catch (Exception ex)
                {
                    return new ApiResult<T> { Success = false, Error = ex.Message };
                }

                IEnumerable<string> setCookies;
                if (response.Headers.TryGetValues("Set-Cookie", out setCookies) && HttpContext.Current?.Session != null)
                {
                    var authCookie = setCookies
                        .Select(c => c.Split(';')[0])
                        .FirstOrDefault(c => c.StartsWith(".AspNetCore.Cookies=", StringComparison.OrdinalIgnoreCase));

                    if (!string.IsNullOrEmpty(authCookie))
                        HttpContext.Current.Session[CookieSessionKey] = authCookie;
                }

                var raw = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResult<T> { Success = false, Error = ExtractError(raw, (int)response.StatusCode) };
                }

                if (string.IsNullOrWhiteSpace(raw) || typeof(T) == typeof(object))
                    return new ApiResult<T> { Success = true, Data = default(T) };

                return new ApiResult<T> { Success = true, Data = Json.Deserialize<T>(raw) };
            }
        }

        private static string ExtractError(string raw, int statusCode)
        {
            if (!string.IsNullOrWhiteSpace(raw))
            {
                try
                {
                    var dict = Json.Deserialize<Dictionary<string, object>>(raw);
                    if (dict != null)
                    {
                        if (dict.ContainsKey("detail") && dict["detail"] != null)
                            return dict["detail"].ToString();
                        if (dict.ContainsKey("title") && dict["title"] != null)
                            return dict["title"].ToString();
                    }
                }
                catch { }
            }
            return $"Request failed ({statusCode})";
        }
    }
}
