using UnityEngine;
using System.Collections;
using System.Collections.Generic;

//For Picking files
using System.IO;
using SimpleFileBrowser;

//For firebase storage
using Firebase;
using Firebase.Extensions;
using Firebase.Storage;
using UnityEngine.UI;
using System;
public class UploadFile : MonoBehaviour
{
    [Header("---Main---")]
    public string FileName;
    FirebaseStorage storage;
    StorageReference storageReference;

    [Header("----Data----")]
    public static UploadFile instance;
    public int ID;
    public bool Uploading;
    public InputField[] NameUrlFile;
    public GameObject[] IconImageCorrect;
    public GameObject[] IconMP3Correct;
    public GameObject[] IconMP4Correct;

    public GameObject[] CheckUpload;
    public GameObject[] ButtonImageCorrect;
    public GameObject[] ButtonMP3Correct;
    public GameObject[] ButtonMP4Correct;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    private void OnEnable()
    {
        for (int i = 0; i < IconImageCorrect.Length; i++){IconImageCorrect[i].SetActive(false);}
        for (int i = 0; i < IconMP3Correct.Length; i++) { IconMP3Correct[i].SetActive(false); }
        for (int i = 0; i < IconMP4Correct.Length; i++) { IconMP4Correct[i].SetActive(false); }
        for (int i=0; i<CheckUpload.Length;i++) { CheckUpload[i].SetActive(false); }
    }
    void Start()    {
       
        storage = FirebaseStorage.DefaultInstance;
        storageReference = storage.GetReferenceFromUrl("gs://mission-game-62b2e.appspot.com/");


    }
    public void CurID(int index) {
        if (Uploading) { MissionManager.instance.errorText(4); return; }

        ID = index;
    }

    public void OnButtonClick(int index){
        FileName = NameUrlFile[index].text;
        if (FileName == string.Empty) { MissionManager.instance.errorText(3); return; }
        if (Uploading) { MissionManager.instance.errorText(4); return; }

        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".jpg", ".png"), new FileBrowser.Filter("Text Files", ".txt", ".pdf"));
        FileBrowser.SetDefaultFilter(".jpg");
        FileBrowser.SetExcludedExtensions(".lnk", ".tmp", ".zip", ".rar", ".exe");
        StartCoroutine(ShowLoadDialogCoroutine());
    }

    IEnumerator ShowLoadDialogCoroutine()
    {
       
        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, true, null, null, "Load Files and Folders", "Load");
        Debug.Log(FileBrowser.Success);

        if (FileBrowser.Success)
        {
            Uploading = true;
            CheckUpload[ID].SetActive(true);
            for (int i = 0; i < FileBrowser.Result.Length; i++)
                Debug.Log(FileBrowser.Result[i]);

            Debug.Log("File Selected");
            try
            {
                byte[] bytes = FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[0]);

                //Editing Metadata
                var newMetadata = new MetadataChange();
                newMetadata.ContentType = "image/jpeg";

                //Create a reference to where the file needs to be uploaded
                StorageReference uploadRef = storageReference.Child("Image/" + FileName);
                Debug.Log("File upload started");
                uploadRef.PutBytesAsync(bytes, newMetadata).ContinueWithOnMainThread((task) => {
                    if (task.IsFaulted || task.IsCanceled)
                    {
                        Debug.Log(task.Exception.ToString());
                    }
                    else
                    {
                        CheckUpload[ID].SetActive(false);
                        IconImageCorrect[ID].SetActive(true);
                        NameUrlFile[ID].enabled = false;
                        ButtonImageCorrect[ID].gameObject.GetComponent<Button>().enabled = false;
                        ButtonMP3Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                        ButtonMP4Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                        Uploading = false;
                        Debug.Log("File Image Uploaded Successfully!");
                    }
                });
            }
            catch {
                FileName = string.Empty;
                NameUrlFile[ID].text = string.Empty;
                Uploading = false;
                CheckUpload[ID].SetActive(false);
            }
        }
        else if (!FileBrowser.Success)
        {
            FileName = string.Empty;
            NameUrlFile[ID].text = string.Empty;
            Uploading = false;
            CheckUpload[ID].SetActive(false);
        }
    }

    //=----------------------------- MP 3 --------------------
    public void OpenFileMP3(int index)
    {

        FileName = NameUrlFile[index].text;
        if (FileName == string.Empty) { MissionManager.instance.errorText(3); return; }
        if (Uploading) { MissionManager.instance.errorText(4); return; }

        FileBrowser.SetFilters(true, new FileBrowser.Filter("Sound", ".wav", ".mp3"), new FileBrowser.Filter("Text Files", ".txt", ".pdf"));
        FileBrowser.SetDefaultFilter(".mp3");
        FileBrowser.SetExcludedExtensions(".lnk", ".tmp", ".zip", ".rar", ".exe");
        StartCoroutine(ShowLoadDialogMP3Coroutine());
    }

    IEnumerator ShowLoadDialogMP3Coroutine()
    {

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, true, null, null, "Load Files and Folders", "Load");

        Debug.Log(FileBrowser.Success);

        if (FileBrowser.Success)
        {
            Uploading = true;
            CheckUpload[ID].SetActive(true);
            for (int i = 0; i < FileBrowser.Result.Length; i++)
                Debug.Log(FileBrowser.Result[i]);

            Debug.Log("File Selected");
            byte[] bytes = FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[0]);
            //Editing Metadata
            var newMetadata = new MetadataChange();
            newMetadata.ContentType = "audio/mpeg";

            //Create a reference to where the file needs to be uploaded
            StorageReference uploadRef = storageReference.Child("MP3/" + FileName);
            Debug.Log("File upload started");
            uploadRef.PutBytesAsync(bytes, newMetadata).ContinueWithOnMainThread((task) => {
                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.Log(task.Exception.ToString());
                }
                else
                {
                    CheckUpload[ID].SetActive(false);
                    IconMP4Correct[ID].SetActive(true);
                    NameUrlFile[ID].enabled = false;
                    ButtonImageCorrect[ID].gameObject.GetComponent<Button>().enabled = false;
                    ButtonMP3Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                    ButtonMP4Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                    Uploading = false;
                    Debug.Log("File Image Uploaded Successfully!");
                }
            });
        }
        else if (!FileBrowser.Success)
        {
            FileName = string.Empty;
            NameUrlFile[ID].text = string.Empty;
            Uploading = false;
            CheckUpload[ID].SetActive(false);
        }
    }


    //=-----------------------------MP4 ------------------------------------------
    public void OpenFileBrowser(int index) {

        FileName = NameUrlFile[index].text;
        if (FileName == string.Empty) { MissionManager.instance.errorText(3); return; }
        if (Uploading) { MissionManager.instance.errorText(4); return; }

        FileBrowser.SetFilters(true, new FileBrowser.Filter("Video", ".mp4", ".avi"), new FileBrowser.Filter("Text Files", ".txt", ".pdf"));
        FileBrowser.SetDefaultFilter(".mp4");
        FileBrowser.SetExcludedExtensions(".lnk", ".tmp", ".zip", ".rar", ".exe");
        StartCoroutine(ShowLoadDialogMP4Coroutine());
    }

    IEnumerator ShowLoadDialogMP4Coroutine()
    {

        yield return FileBrowser.WaitForLoadDialog(FileBrowser.PickMode.FilesAndFolders, true, null, null, "Load Files and Folders", "Load");

        Debug.Log(FileBrowser.Success);

        if (FileBrowser.Success)
        {
            Uploading = true;
            CheckUpload[ID].SetActive(true);
            for (int i = 0; i < FileBrowser.Result.Length; i++)
                Debug.Log(FileBrowser.Result[i]);

            Debug.Log("File Selected");
            byte[] bytes = FileBrowserHelpers.ReadBytesFromFile(FileBrowser.Result[0]);
            //Editing Metadata
            var newMetadata = new MetadataChange();
            newMetadata.ContentType = "video/mp4";

            //Create a reference to where the file needs to be uploaded
            StorageReference uploadRef = storageReference.Child("MP4/" + FileName);
            Debug.Log("File upload started");
            uploadRef.PutBytesAsync(bytes, newMetadata).ContinueWithOnMainThread((task) => {
                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.Log(task.Exception.ToString());
                }
                else
                {
                    CheckUpload[ID].SetActive(false);
                    IconMP4Correct[ID].SetActive(true);
                    NameUrlFile[ID].enabled = false;
                    ButtonImageCorrect[ID].gameObject.GetComponent<Button>().enabled = false;
                    ButtonMP3Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                    ButtonMP4Correct[ID].gameObject.GetComponent<Button>().enabled = false;
                    Uploading = false;
                    Debug.Log("File Image Uploaded Successfully!");
                }
            });


        }
        else if (!FileBrowser.Success)
        {
            FileName = string.Empty;
            NameUrlFile[ID].text = string.Empty;
            Uploading = false;
            CheckUpload[ID].SetActive(false);
        }
    }
}
