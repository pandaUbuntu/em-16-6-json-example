using System;
using System.IO;
using Newtonsoft.Json;

namespace WindowsFormsApp17
{
    public class SaveLoadService
    {
        private static string filePath = "user.json";
        private static JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Formatting.Indented
        };

        public static void SaveUser(User user)
        {
            string json = JsonConvert.SerializeObject(user, jsonSettings);
            File.WriteAllText(filePath, json);
        }

        public static User LoadUser()
        {
            if (!File.Exists(filePath))
                throw new Exception("User file not found.");

            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<User>(json, jsonSettings);
        }
    }
}
