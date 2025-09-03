using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Manager : MonoBehaviour
{
    [SerializeField] private GameObject fadeCanvas;
    
    public void PlayGameButton()
    {
        StartCoroutine(LoadScene());
    }

    public void QuitGameButton()
    {
        Application.Quit();
    }

    IEnumerator LoadScene()
    {
        fadeCanvas.SetActive(true);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(2);
        asyncLoad.allowSceneActivation = false;

        yield return new WaitForSeconds(5f);

        // Ora attiva la scena
        asyncLoad.allowSceneActivation = true;

    }
}
