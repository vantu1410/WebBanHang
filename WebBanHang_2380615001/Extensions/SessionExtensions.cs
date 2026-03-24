using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace WebBanHang_2380615001.Extensions
{
    public static class SessionExtensions
    {
        // Lưu đối tượng vào Session dưới dạng chuỗi JSON
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        // Lấy đối tượng từ Session bằng cách giải mã chuỗi JSON
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
