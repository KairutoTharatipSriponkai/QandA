using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScenes : MonoBehaviour
{
    public static LoadingScenes instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadScene(string NameScene) {
        StartCoroutine(LoadNextScene(NameScene));
        Debug.Log("Loading...");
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
}
