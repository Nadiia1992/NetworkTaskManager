using System.Runtime.Serialization.Json;
using System.Runtime.Serialization;
using System.Text;


namespace ClassLibrarySerialization
{
    public class Serialization_Deserialization
    {
        public byte[] SerializeObject<T>(T obj)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));

            using (MemoryStream ms = new MemoryStream())
            {
                serializer.WriteObject(ms, obj);
                return ms.ToArray();
            }
        }

        public T DeserializeObject<T>(byte[] jsonData, int bytesRec)
        {
            DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));


            using (MemoryStream ms = new MemoryStream(jsonData, 0 , bytesRec))
            {
                return (T)serializer.ReadObject(ms);
            }
        
    }
}
}
