using UnityEngine;
using System;
using System.Globalization;
using System.IO;
using Random = UnityEngine.Random;

public class SerializationTest : MonoBehaviour
{
    private const string FileName = "alpha-test.json";

    public string manualFileName;
    // private string _manualFileName;
    
    private DocumentData _currentDocument;
    [SerializeField] private bool isCustomDocument;

    private DocumentData _selectedDocument;
    private string _fileToLoad;

    private const string LastDocumentKey = "LastDocumentPath";
    public string mostRecentFile { get; protected set; }
    
    private string _currentFilePath;

    private void Awake()
    {
        if (_currentDocument == null)
        {
            Debug.LogWarning("On Awake: No document found!");
        }
    }

    private void Start()
    {
        string lastPath = PlayerPrefs.GetString(LastDocumentKey, string.Empty);
        
        if (!string.IsNullOrEmpty(lastPath) && File.Exists(lastPath))
        {
            LoadFromPath(lastPath);
        }
        else
        {
            CreateTestDocument();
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
        _currentFilePath = Application.persistentDataPath + "/" + _currentDocument.documentName;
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
            // good enough Unique ID Generator
            id = Guid.NewGuid().ToString("N"),
            
            type = (ShapeType)Random.Range(0, Enum.GetNames(typeof(ShapeType)).Length),
            
            position = new Vector2(Random.Range(-100f, 100f), Random.Range(-100f, 100f)),
            size = new Vector2(Random.Range(-100f, 100f), Random.Range(-100f, 100f)),
            
            fillColor = Random.ColorHSV()
        };
        
        Debug.Log($"Added shape with id: {randomShape.id}");
        Debug.Log($"Type: {randomShape.type}");
        
        _currentDocument.shapes.Add(randomShape);
        Debug.Log($"Added ID: {randomShape.id} to {_currentDocument}'s list!");
        
        var targetedFileName = _currentDocument.documentName + ".json";
        
        // Save to the current targeted document, with that filename?
        FileHandler.SaveToJSON(_currentDocument, targetedFileName);
        
        Debug.Log($"Maybe it saved the newly added random shape? See: " + Application.persistentDataPath + "/" + targetedFileName);
        Debug.Log($"Does the FileName match the document name: {_currentDocument.documentName} ?");

        _selectedDocument = _currentDocument;
    }

    // TODO: MAKE THAT FILENAME DYNAMIC SOMEHOW
    [ContextMenu("Load Test Document")]
    private void LoadTestDocument()
    {
        // Will get null ref if you quit play and try again next session.
        // Should add if/else with the fallback or error handling here.

        if (_fileToLoad == null)
        {
            Debug.LogError("No file to load found - Falling back!");
            _fileToLoad = FileName;
        }
        else
        {
            _fileToLoad = _selectedDocument.documentName + ".json";    
        }
        
        _fileToLoad = Application.persistentDataPath + "/" + _fileToLoad;
        
        // Read document from disk
        DocumentData loadedDocument =
            FileHandler.ReadFromJSON<DocumentData>(_fileToLoad);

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
            Debug.Log($"shape count: {loadedDocument.shapes.Count}");
            Debug.Log("First shape ID: " +
                      loadedDocument.shapes[0].id);
        }

        foreach (var shape in loadedDocument.shapes)
        {
            Debug.Log("Shape ID: " + shape.id);
            Debug.Log("Type: " + shape.type);
        }
    }
    
    private void LoadFromPath(string path)
    {
        DocumentData loadedDocument =
            FileHandler.ReadFromJSONAtPath<DocumentData>(path);

        if (loadedDocument == null)
        {
            Debug.LogError("Failed to load document.");
            return;
        }

        _currentDocument = loadedDocument;
        _currentFilePath = path;

        PlayerPrefs.SetString(LastDocumentKey, path);
        PlayerPrefs.Save();

        Debug.Log("Restored document: " +
                  _currentDocument.documentName);
    }
    
    // TODO: USE SaveToJSONAtPath over old save maybe? Somewhere??
}