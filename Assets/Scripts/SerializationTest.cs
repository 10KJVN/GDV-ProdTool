using UnityEngine;
using System;
using System.Globalization;
using Random = UnityEngine.Random;

public class SerializationTest : MonoBehaviour
{
    private const string FileName = "alpha-test.json";

    public string manualFileName;
    // private string _manualFileName;
    
    private DocumentData currentDocument;

    private void Awake()
    {
        if (currentDocument == null)
        {
            Debug.LogWarning("On Awake: No document found!");
        }
    }

    private void Start()
    {
        if (currentDocument == null)
        {
            Debug.LogWarning("On Start: Still no document found!");
        }
    }

    [ContextMenu("Create Document with inserted name")]
    private void CreateTestDocument()
    {
        DocumentData newDocument = new()
        {
            documentId = Guid.NewGuid().ToString(),
            documentName = manualFileName,
        };
        
        FileHandler.SaveToJSON(newDocument, (manualFileName + ".json"));
        Debug.Log($"Created document with name: {newDocument.documentName}");
        
        currentDocument = newDocument;
        Debug.Log($"Current Targeted document cached as: {currentDocument.documentName}");
    }

    [ContextMenu("Save Test Document")]
    private void SaveTestDocument()
    {
        // Create a new document
        DocumentData document = new DocumentData
        {
            documentId = Guid.NewGuid().ToString(),
            documentName = "My First Document"
        };

        // Add a test shape
        ShapeData shape = new ShapeData
        {
            id = "shape_001",
            position = new Vector2(100, 200),
            size = new Vector2(150, 150),
            fillColor = Color.cyan
        };

        document.shapes.Add(shape);

        // Save document
        FileHandler.SaveToJSON(document, FileName);

        Debug.Log("Document saved!");
        Debug.Log(Application.persistentDataPath + "/" + FileName);
    }

    [ContextMenu("Add Random Shape")]
    private void AddRandomShape()
    {
        var randomShape = new ShapeData
        {
            // Maybe refactor to Hash w/ Unique ID
            id = Random.Range(0f, 999f).ToString(),
            
            type = (ShapeType)Random.Range(0, Enum.GetNames(typeof(ShapeType)).Length),
            
            position = new Vector2(Random.Range(-100f, 100f), Random.Range(-100f, 100f)),
            size = new Vector2(Random.Range(-100f, 100f), Random.Range(-100f, 100f)),
            
            fillColor = Random.ColorHSV()
        };
        
        Debug.Log($"Added shape with id: {randomShape.id}");
        Debug.Log($"Type: {randomShape.type}");
        Debug.Log($"Position: {randomShape.position}");
        Debug.Log($"Size: {randomShape.size}");
        Debug.Log($"Fill Color: {randomShape.fillColor}");
        
        currentDocument?.shapes.Add(randomShape);
        Debug.Log($"Added this shape: {randomShape.id} to the list!");
        
        // Save to the current targeted document, with that filename?
        FileHandler.SaveToJSON(currentDocument, currentDocument.documentName);
        
        Debug.Log($"Maybe it saved the newly added random shape? See:" + Application.persistentDataPath + "/" + FileName);
        Debug.Log($"Does the FileName match the {currentDocument.documentName} file?");
    }

    [ContextMenu("Load Test Document")]
    private void LoadTestDocument()
    {
        // Read document from disk
        DocumentData loadedDocument =
            FileHandler.ReadFromJSON<DocumentData>(FileName);

        if (loadedDocument == null)
        {
            Debug.LogWarning("No document found!");
            return;
        }

        Debug.Log("Loaded: " + loadedDocument.documentName);
        Debug.Log("Document ID: " + loadedDocument.documentId);
        Debug.Log("Shapes: " + loadedDocument.shapes.Count);

        if (loadedDocument.shapes.Count > 0)
        {
            Debug.Log("First shape ID: " +
                      loadedDocument.shapes[0].id);
        }
    }
}