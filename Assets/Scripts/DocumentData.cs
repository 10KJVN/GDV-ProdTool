using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Initial conceptual mock up of relationship between data
/// 1. Document is the thing you'd save, as a file?
/// 2. Shape representing the thing you've worked on?
/// </summary>

[Serializable]
public class DocumentData
{
    // alleen int, float en strings kunnen worden gesaved
    public int schemaVersion = 1;
    public string documentName = "Untitled";
    public string documentId;
    
    public List<ShapeData> shapes = new();
    
    // JSON related fields
    public string fullPath;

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

    private void CheckIfFileExists()
    {
        if (File.Exists(fullPath))
        {

            // Returns a string with all information of the file in it.
            // And converts it into an object thanks to 'FromJson'

        }
        StreamReader reader = new StreamReader(fullPath);
        DocumentData saveData = JsonUtility.FromJson<DocumentData>(reader.ReadToEnd());

        // Copy the data from the SD to an object you'd want to use.
        shapes[0].id = saveData.documentId;
            
        // Cleanup  
        reader.Close();
        reader.Dispose();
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