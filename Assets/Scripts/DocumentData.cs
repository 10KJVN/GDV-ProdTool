using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Initial conceptual mock up of relationship between data
/// 1. Document is the thing you'd save, as a file?
/// 2. Shape representing the thing you've worked on?
/// </summary>

[Serializable]
public class DocumentData
{
    public int schemaVersion = 1;
    public string documentName = "Untitled";
    public List<ShapeData> shapes = new();

    public DocumentData()
    {
        Debug.Log("CTOR: " + documentName);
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