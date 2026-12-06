using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Initial conceptual mock up of relationship between data
/// 1. Document is the thing you'd save, as a file?
/// 2. Shape representing the thing you've worked on?
/// </summary>

[Serializable] [CreateAssetMenu(fileName = "DocumentData", menuName = "MyTool/DocumentData")]
public class DocumentData : ScriptableObject
{
    // alleen int, float en strings kunnen worden gesaved
    public int schemaVersion = 1;
    public string documentName = "Untitled";
    public string fullPath;
    
    //public List<ShapeData> shapes = new();

    public DocumentData()
    {
        Debug.Log("CTOR: " + documentName);
        ValidateContext();
    }

    // Checks whether app is in editor or standalone context
    private void ValidateContext()
    {
        if (Application.isEditor)
        {
            fullPath = Application.dataPath + documentName + ".txt";
        }
        else
        {
            fullPath = Application.persistentDataPath + documentName + ".txt";
        }
        
        // De streamwriter kan een file path openen.
        // Het tweede argument geeft aan of je dingen wilt toevoegen aan de bestaande file
        // of alle data wilt overriden.
        
        StreamWriter writer = new StreamWriter(fullPath, false);
        writer.WriteLine(JsonUtility.ToJson(this, true));
        writer.Close();
        writer.Dispose();
    }
}

[Serializable]
public class ShapeData
{
    public string id;
    public Vector2 position;
    public Vector2 size;
    public Color fillColor;
}