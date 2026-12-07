using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using SFB;
using UnityEngine;

public class FileManager : MonoBehaviour
{
    // What the user is currently working on.
    public DocumentData CurrentDocument { get; private set; }

    // Remembers where that document is saved.
    public string CurrentFilePath { get; private set; }
    
    // Creates a document in MEMORY.
    [ContextMenu("Create New Document")]
    public void NewDocument()
    {
        CurrentDocument = new DocumentData
        {
            documentName = "Untitled",
            documentId = Guid.NewGuid().ToString(),
            shapes = new List<ShapeData>()
        };

        CurrentFilePath = null;
        Debug.Log("Document created!");
        
        // Notify canvas to display the new document.
    }
    
    // Overwrite the existing document file.
    [ContextMenu("Save Document")]
    public void Save()
    {
        if (CurrentDocument == null)
        { 
            return;
        }

        if (string.IsNullOrEmpty(CurrentFilePath))
        {
            SaveAs();
            return;
        }

        FileHandler.SaveToJSONAtPath(
            CurrentDocument,
            CurrentFilePath
        );
        
        Debug.Log("Document saved!");
    }

    // Ask the user 'where to save?'
    private void SaveAs()
    {
        Debug.Log("Save As not yet functional");
        //CurrentDocument.documentName =
        // Reflect or track the typed File text??
    }
    
    [ContextMenu("Load Document")]
    public void LoadDocument()
    {
        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "Open Document",
            Application.persistentDataPath,
            "json",
            false
        );

        if (paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
        {
            return;
        }

        string path = paths[0];

        DocumentData loadedDocument =
            FileHandler.ReadFromJSONAtPath<DocumentData>(path);

        if (loadedDocument == null)
        {
            Debug.LogError("Could not load document.");
            return;
        }

        CurrentDocument = loadedDocument;
        CurrentFilePath = path;

        // Notify canvas to display the loaded document.
        
        Debug.Log("Document loaded!");
    }
}