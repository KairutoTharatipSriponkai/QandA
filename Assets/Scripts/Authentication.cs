using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Auth;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class Authentication : MonoBehaviour
{
    private FirebaseAuth firebaseAuth;
    public InputField email_input, password_input, fullname_input;
    public Text[] ErrorTxt;

    [Header("---uid firebase---")]
    public string uid;
    DatabaseReference databaseReference;


    private void OnEnable()
    {
        for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
    }

    void Start()
    {
        uid = PlayerPrefs.GetString("uid");
        firebaseAuth = FirebaseAuth.DefaultInstance;
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SignUp() {
        string email, password, fullname;
        email = email_input.text;
        password = password_input.text;
        fullname = fullname_input.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullname))
        {
            errorText(0);
            return;
        }

        firebaseAuth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWith(task => {
            if (task.IsCanceled)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                return;
            }

            // Firebase user has been created.
            Firebase.Auth.AuthResult newUser = task.Result;
            Debug.LogFormat("Firebase user created successfully: {0} ({1})",
                newUser.User.DisplayName, newUser.User.UserId);

            //=------- Respone data ---------
            databaseReference.Child("Users").Child(newUser.User.UserId);
            databaseReference.Child("Users").Child(newUser.User.UserId).Child("Email").SetValueAsync(email);
            databaseReference.Child("Users").Child(newUser.User.UserId).Child("FullName").SetValueAsync(fullname);
            databaseReference.Child("Users").Child(newUser.User.UserId).Child("Uid").SetValueAsync(newUser.User.UserId);

            StartCoroutine(LoadNextScene("LoginScene"));
        });

    }
    IEnumerator LoadNextScene(string NameScene)
    {

        AsyncOperation operation = SceneManager.LoadSceneAsync(NameScene);
        while (!operation.isDone)
        {
            float ProgressValue = Mathf.Clamp01(operation.progress / Time.fixedDeltaTime);
            //imageLoading.fillAmount = ProgressValue;
            yield return null;
        }
    }
    public void errorText(int index) {
        for (int i=0; i<ErrorTxt.Length; i++) {
            if (i == index) { ErrorTxt[i].gameObject.SetActive(true); }
            else { ErrorTxt[i].gameObject.SetActive(false); }
        }
    }
}
