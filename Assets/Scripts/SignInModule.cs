using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Auth;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Unity.VisualScripting;

public class SignInModule : MonoBehaviour
{
    private FirebaseAuth firebaseAuth;
    public InputField email_input, password_input;
    public Text[] ErrorTxt;

    private void OnEnable()
    {
        for (int i = 0; i < ErrorTxt.Length; i++) { ErrorTxt[i].gameObject.SetActive(false); }
    }
    void Start()
    {
        firebaseAuth = FirebaseAuth.DefaultInstance;
    }

    public void LoginAction() {
        string email, password;
        email = email_input.text;
        password = password_input.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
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
            Firebase.Auth.AuthResult result = task.Result;
            Debug.LogFormat("Firebase user created successfully: {0} ({1})",
                result.User.DisplayName, result.User.UserId);
        });
    }

    public void errorText(int index)
    {
        for (int i = 0; i < ErrorTxt.Length; i++)
        {
            if (i == index) { ErrorTxt[i].gameObject.SetActive(true); }
            else { ErrorTxt[i].gameObject.SetActive(false); }
        }
    }
}
