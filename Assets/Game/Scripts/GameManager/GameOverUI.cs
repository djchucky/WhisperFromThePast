using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] GameObject gameOverCanvas;
    [SerializeField] GameObject fadeCanvas;

    private void OnEnable()
    {
        GameManager.OnGameOver += GameOverScreen;
    }

    private void OnDisable()
    {
        GameManager.OnGameOver -= GameOverScreen;
    }

    public void GameOverScreen()
    {
        StartCoroutine(LoadGameOverScreen());
    }

    IEnumerator LoadGameOverScreen()
    {
        fadeCanvas.gameObject.SetActive(false);
        yield return null;
        fadeCanvas.gameObject.SetActive(true);
        Animator animator = fadeCanvas.GetComponentInChildren<Animator>();
        AnimatorStateInfo animatorInfo = animator.GetCurrentAnimatorStateInfo(0);
        float animationLenght = animatorInfo.length;
        yield return new WaitForSeconds(animationLenght);
        gameOverCanvas.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    public void StartGameButton()
    {
        StartCoroutine(ClickButton(2));
    }

    public void MenuButton()
    {
        StartCoroutine(ClickButton(1));
    }

    public void QuitButton()
    {
        Application.Quit();
    }


    IEnumerator ClickButton(int sceneNumber)
    {
        float animationDuration = 1f;
        GetComponent<Animator>().SetTrigger("Clicked");

        AnimatorStateInfo animStateInfo = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);

        while (!animStateInfo.IsName("FadeOut_GameOver_UI"))
        {
            yield return null;
            animStateInfo = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        }

        animationDuration = animStateInfo.length;
        Debug.Log("Durata dell'animazione: " + animationDuration);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneNumber);
        asyncLoad.allowSceneActivation = false;

        yield return new WaitForSeconds(animationDuration);

        asyncLoad.allowSceneActivation = true;
    }
}
