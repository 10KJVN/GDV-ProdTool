using UnityEngine;
using System;

public class SerializationTest : MonoBehaviour
{
    private const string FileName = "alpha-test.json";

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