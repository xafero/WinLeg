using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace WinLeg.Common
{
    public static class JsonTool
    {
        private static JsonSerializerSettings GetConfig()
        {
            return new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Converters = { new StringEnumConverter() },
                Formatting = Formatting.Indented
            };
        }

        public static T Read<T>(string json)
        {
            var config = GetConfig();
            return JsonConvert.DeserializeObject<T>(json, config);
        }

        public static string Write(object obj)
        {
            var config = GetConfig();
            return JsonConvert.SerializeObject(obj, config);
        }
    }
}