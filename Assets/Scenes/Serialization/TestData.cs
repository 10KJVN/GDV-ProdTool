using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine;

namespace AmazingTool_2026
{
	public class TestData // TODO: Implement Serialization Interfaces
	{
		public string name = "default";

		[OptionalField(VersionAdded = 2)]
		public string lastName = "lastName";

		public float someFloat = 10f;
		public int someInt = 10;
		public List<int> someListOfData = new List<int>();

		public TestData()
		{
			Debug.Log("Constructor: " + name);
		}

		// TODO: Implement Serialization Attribute Callbacks
	}
}