using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Data class
/// </summary>

[Serializable]
public class DocumentData
{
    public int schemaVersion = 1;
    
    public string documentName = "Untitled";
    
    // Identifies the document
    public string documentId;
    
    public List<ShapeData> shapes = new();
}

[Serializable]
public class ShapeData
{
    // Identifies an individual shape
    public string id; 
    
    public ShapeType type;
    
    public Vector2 position;
    public Vector2 size;
    
    public Color fillColor;
}

public enum ShapeType
{
    Rectangle,
    Circle
}