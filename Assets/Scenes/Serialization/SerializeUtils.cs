using System.IO;
using System.Xml.Serialization;
using UnityEngine;

namespace AmazingTool_2026
{
	public interface ISerializationStrategy<T>
	{
		T Deserialize(Stream stream); // aka Load
		void Serialize(Stream stream, T data); // aka Save
	}

	// Strategy Pattern's option 01: XML
	public class XmlStrategy<T> : ISerializationStrategy<T>
	{
		private XmlSerializer formatter;

		public XmlStrategy()
		{
			formatter = new XmlSerializer(typeof(T));
		}

		public T Deserialize(Stream stream)
		{
			T data = default(T);
			data = (T)formatter.Deserialize(stream);
			return data;
		}

		public void Serialize(Stream stream, T data)
		{
			formatter.Serialize(stream, data);
		}
	}


	// Strategy Pattern's option 02: JSON 
	public class JsonStrategy<T> : ISerializationStrategy<T>
	{

		public JsonStrategy()
		{
		}

		public T Deserialize(Stream stream)
		{
			using (StreamReader reader = new StreamReader(stream))
			{
				string json = reader.ReadToEnd();
				return JsonUtility.FromJson<T>(json);
			}
		}

		public void Serialize(Stream stream, T data)
		{
			using (StreamWriter writer = new StreamWriter(stream))
			{
				string json = JsonUtility.ToJson(data);
				writer.Write(json);
				writer.Flush();
				writer.Close();
			}
		}
	}

	// Alternative: Pure Binary Strategy (for primitive/simple types)
	// This approach manually serializes fields - useful for performance-critical scenarios
	public class PureBinaryStrategy<T> : ISerializationStrategy<T> where T : IBinarySerializable, new()
	{
		public T Deserialize(Stream stream)
		{
			using (BinaryReader reader = new BinaryReader(stream))
			{
				T data = new T();
				data.DeserializeFromBinary(reader);
				return data;
			}
		}

		public void Serialize(Stream stream, T data)
		{
			using (BinaryWriter writer = new BinaryWriter(stream))
			{
				data.SerializeToBinary(writer);
			}
		}
	}

	// Interface for types that can serialize themselves to binary
	public interface IBinarySerializable
	{
		void SerializeToBinary(BinaryWriter writer);
		void DeserializeFromBinary(BinaryReader reader);
	}
}