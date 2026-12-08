using UnityEngine;
using System;
using System.Globalization;
using Random = UnityEngine.Random;

public class SerializationTest : MonoBehaviour
{
    private const string FileName = "alpha-test.json";

    public string manualFileName;
    // private string _manualFileName;
    
    private DocumentData _currentDocument;
    [SerializeField] private bool isCustomDocument;

    private DocumentData _selectedDocument;

    public string mostRecentFile { get; protected set; }

    private void Awake()
    {
        if (_currentDocument == null)
        {
            Debug.LogWarning("On Awake: No document found!");
        }
    }

    private void Start()
    {
        if (_currentDocument == null)
        {
            Debug.LogWarning("On Start: Still no document found!");
            _selectedDocument = null;
        }
    }

    [ContextMenu("Create Document")]
    private void CreateTestDocument()
    {
        if (string.IsNullOrEmpty(manualFileName))
        {
            // Create a new document - using fallback
            DocumentData document = new DocumentData
            {
                documentId = Guid.NewGuid().ToString(),
                documentName = "My Fallback DocumentName!"
            };
            
            _currentDocument = document;
        }
        else
        {
            // Creates a new document w/ manually assigned name.
            DocumentData newDocument = new()
            {
                documentId = Guid.NewGuid().ToString(),
                documentName = manualFileName,
            };
            
            _currentDocument = newDocument;
        }
        
        Debug.Log($"Current Document is: " + _currentDocument);
    }

    [ContextMenu("Save Test Document")]
    private void SaveTestDocument()
    {
        // Create a new document
        // DocumentData document = new DocumentData
        // {
        //     documentId = Guid.NewGuid().ToString(),
        //     documentName = "My First Document"
        // };

        // Add a test shape
        // ShapeData shape = new ShapeData
        // {
        //     id = "shape_001",
        //     position = new Vector2(100, 200),
        //     size = new Vector2(150, 150),
        //     fillColor = Color.cyan
        // };
        
        //AddRandomShape();

        // _currentDocument.shapes.Add(shape);

        // Save document

        var fallbackFileName = FileName; // const member var, ln 8
        var customFileName = _currentDocument.documentName + ".json";
        
        // var locallySelectedDocument = _selectedDocument; // should be null here.
        var fallbackDocument = false;
        var customDocument = false;

        if (string.IsNullOrEmpty(customFileName))
        {
            FileHandler.SaveToJSON(_currentDocument, fallbackFileName);
            fallbackDocument = true;
            
            Debug.Log("Document saved! AS FALLBACK !");
            Debug.Log(Application.persistentDataPath + "/" + fallbackFileName);
        }
        else
        {
            FileHandler.SaveToJSON(_currentDocument, customFileName);
            customDocument = true;
            
            Debug.Log("Document saved! AS CUSTOM !");
            Debug.Log(Application.persistentDataPath + "/" + customFileName);
        }

        if (fallbackDocument)
        {
            isCustomDocument = false;
        }

        if (customDocument)
        {
            isCustomDocument = true;
        }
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
        
        _currentDocument.shapes.Add(randomShape);
        Debug.Log($"Added ID: {randomShape.id} to {_currentDocument}'s list!");
        
        // Save to the current targeted document, with that filename?
        FileHandler.SaveToJSON(_currentDocument, _currentDocument.documentName);
        
        Debug.Log($"Maybe it saved the newly added random shape? See: " + Application.persistentDataPath + "/" + FileName);
        Debug.Log($"Does the FileName match the {_currentDocument.documentName} file?");
    }

    // TODO: MAKE THAT FILENAME DYNAMIC SOMEHOW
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