using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using SFB;
using UnityEngine;
using UnityEngine.UIElements;

namespace AmazingTool_2026
{
    /// <summary>
    /// User facing interface allowing them to click options such as:
    /// Create, save, load. Eventually open etc.
    /// </summary>
    public class UIController : MonoBehaviour
    {
        public TextField fileNameInput;
        public Button createButton, saveButton, loadButton;
        public TestData myData;
        public DocumentData myMockDocument;

        public TextField nameField, intField, floatField;
        public VisualElement dataEditor;

        // TODO: Add Serializers (xml, json), (replace with strategy for binary later)
        public XmlSerializer xmlFormatter;
        
        public XmlStrategy<TestData> xmlStrategy;
        public JsonStrategy<TestData> jsonStrategy = new();
        
        public DocumentSerializer documentSerializer = new();

        private string activeUrl = null;

		// Start is called before the first frame update
		void Start()
        {
		    #region UI Init
		    var root = GetComponent<UIDocument>().rootVisualElement;

            // file input field
            fileNameInput = root.Q<TextField>("filename");

            // get top level buttons
            createButton = root.Q<Button>("create");
            saveButton = root.Q<Button>("save");
            loadButton = root.Q<Button>("load");

            // get data editor & child name field
            dataEditor = root.Q<VisualElement>("data-editor");
            nameField = dataEditor.Q<TextField>("name");
            intField = dataEditor.Q<TextField>("int");
            floatField = dataEditor.Q<TextField>("float");

            // implement button reactions
            createButton.clicked += CreateButton_clicked;
            saveButton.clicked += SaveButton_clicked;
            loadButton.clicked += LoadButton_clicked;

            StartCoroutine(ChangeChecker());
            #endregion

            // TODO: Initialize serializer(s)
            xmlFormatter = new XmlSerializer(typeof(TestData)); // a xml-styled formatter for TestData fields?

            xmlStrategy = new XmlStrategy<TestData>();
            Debug.Log($"{xmlStrategy}: XML Strategy exists?");
        }

        IEnumerator ChangeChecker() {
            // TODO: Focus Events... apply changes on select/deselect/return/..., etc.
            while( Application.isPlaying ) {
                ApplyChanges();
                yield return new WaitForSeconds(1f);
		    }

            Debug.Log("EXIT");
	    }

	    private void CreateButton_clicked() 
        {
            Debug.Log("CREATE");
            string url = StandaloneFileBrowser.SaveFilePanel("Select File", Application.persistentDataPath, "newFile.txt", "");

			// TODO: CREATE

        }

        public void LoadButton_clicked()
        {
            Debug.Log("LOAD");
            string[] url = StandaloneFileBrowser.OpenFilePanel("Select File", Application.persistentDataPath, "*", false);

			// TODO: LOAD
            //xmlSerializer.Deserialize(xmlReader:);

			UpdateEditorDisplay();
        }

        public void SaveButton_clicked() 
        {
            Debug.Log("SAVE");
            string url = StandaloneFileBrowser.SaveFilePanel("Select File", Application.persistentDataPath, "newFile.txt", "");

            if (string.IsNullOrEmpty(activeUrl)) return;    // invalid

            // TODO: SAVE
            //xmlSerializer.Serialize(url, myData);
            FileHandler.SaveToJSON(url, myData.name);
            Debug.Log("SAVE input has been received"); //???
            
            //FileHandler.SaveToJSON(url, myMockDocument.documentName);
        }

	    #region UI stuff

	    private void ApplyChanges() {
            if (myData == null) myData = new TestData();

            myData.name = nameField.text;
            myData.someInt = SanitizeInt(intField);
            myData.someFloat = SanitizeFloat(floatField);

            // if (myMockDocument == null) myMockDocument = new DocumentData();
            // myMockDocument.documentName = nameField.text;
        }

        private int SanitizeInt( TextField field ) {
            string sanitized;
            int retVal = 0;
            try
            {
                sanitized = Regex.Replace(field.text, @"[^-+0-9]", "");//"[^0-9]"
                retVal = int.Parse(sanitized);
                sanitized = retVal.ToString();
                field.SetValueWithoutNotify(sanitized);
            }
            catch (System.OverflowException e)
            {
			    retVal = int.MaxValue;
			    sanitized = retVal.ToString();
			    field.SetValueWithoutNotify(sanitized);
		    }
            catch (System.FormatException e)
            {
                if (field.panel.focusController.focusedElement == field)
                    sanitized = field.text;
                else
                {
                    Debug.LogWarning("Format exception: " + e.Message);
                    sanitized = "0";
                    field.SetValueWithoutNotify(sanitized);
                }
            }
            return retVal;
        }

        private float SanitizeFloat( TextField field ) {
            string sanitized;
            float retVal = 0;
            try
            {
                sanitized = Regex.Replace(field.text, @"[^-+0-9\.eE]", ""); //"[^-0-9.]"
                retVal = float.Parse(sanitized);
                sanitized = retVal.ToString();
                field.SetValueWithoutNotify(sanitized);
            }
            catch (System.FormatException e)
            {
                if (field.panel.focusController.focusedElement == field)
                    sanitized = field.text;
                else
                {
                    Debug.LogWarning("Format exception: " + e.Message);
                    sanitized = "0";
                    field.SetValueWithoutNotify(sanitized);
                }
            }
            return retVal;
        }

        private void UpdateEditorDisplay() {
            nameField.SetValueWithoutNotify(myData.name);
            intField.SetValueWithoutNotify(myData.someInt.ToString()); 
            floatField.SetValueWithoutNotify(myData.someFloat.ToString());
        }
        #endregion
    }
}