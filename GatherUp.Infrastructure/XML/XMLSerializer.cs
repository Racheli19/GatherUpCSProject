using System;
using System.IO;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public static class XMLSerializer
    {
        public static void SaveToFile<T>(string filePath, T data) where T : class, new()
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            var serializer = new XmlSerializer(typeof(T));

            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, data);
            }
        }

        public static T LoadFromFile<T>(string filePath) where T : class, new()
        {

            if (!File.Exists(filePath))
            {
                return new T();
            }

            var serializer = new XmlSerializer(typeof(T));

            using (var reader = new StreamReader(filePath))
            {
                var result = serializer.Deserialize(reader) as T;
                return result ?? new T();
            }
        }
    }
}