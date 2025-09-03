using FPS.Audio;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private GameObject player;
    private AudioManager audioManager;

    private bool isAlive = true;
    private bool gameOver = false;
    private bool isGamePaused = false;

    [Header("Game Over Settings + Camera")]
    [SerializeField] GameObject mainCamera;
    [SerializeField] GameObject cameraJumpScare;
    [SerializeField] AudioClip jumpScareAudio;
    [SerializeField] GameObject jumpScareCanvas;

    public delegate void GameStateChanged();
    
    //Observer pattern
    public static event GameStateChanged OnPlayerDied;
    public static event GameStateChanged OnGameOver;

    [Header("Pause Settings")]
    [SerializeField] GameObject canvasPause;
    [SerializeField] Button[] canvasPauseButtons;
    [SerializeField] GameObject canvasOptions;

    [Header("Voice Subtitle Canvas")]
    [Space(10)]
    [SerializeField] GameObject voiceSubtitleCanvas;

    private void Start()
    {
        player = GameObject.Find("Player");
        audioManager = FindAnyObjectByType<AudioManager>();
        Cursor.visible = false;
        voiceSubtitleCanvas.SetActive(false);
    }

    private void Update()
    {
        SetGamePause();
    }

    //Game Over Functions

    public void SetIsAlive(bool state)
    {
        isAlive = state;

        if(!isAlive && OnPlayerDied != null)
        {
            OnPlayerDied();
        }

    }

    public void SetGameOver(bool state)
    {
        gameOver = state;

        if(gameOver && OnGameOver != null)
        {
            OnGameOver();
        }
    }

    public void GameOverJumpscare()
    {
        GameObject crossHair = GameObject.Find("CrosshairCanvas/Crosshair");
        player.GetComponent<Mover>().CanMove = false;
        player.GetComponent<Mover>().CanLook = false;
        crossHair.SetActive(false);

        audioManager.PlaySfxEffect(jumpScareAudio, 1f);
        cameraJumpScare.SetActive(true);
        mainCamera.SetActive(false);
        jumpScareCanvas.SetActive(true);
        
    }

    // Public variables 

    public bool IsAlive()
    {
        return isAlive;
    }

    public bool IsGameOver()
    {
        return gameOver;
    }

    public bool IsGamePaused()
    {
        return isGamePaused;
    }

    // Pause - Resume Functions + Buttons

    public void SetGamePause()
    {
        if (isGamePaused)
        {
            ResumeGame();
        }

        else
        {
            PauseGame();
        }
    }

    private void PauseGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isGamePaused)
        {
            isGamePaused = true;
            Debug.Log("Pause is " + isGamePaused);
            Time.timeScale = 0;

            canvasPause.SetActive(true);
            foreach (Button button in canvasPauseButtons)
            {
                button.enabled = true;
            }
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
    }

    private void ResumeGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && isGamePaused)
        {
            isGamePaused = false;
            Debug.Log("Pause is " + isGamePaused);
            Time.timeScale = 1;

            canvasPause.SetActive(false);
            canvasOptions.SetActive(false);
            foreach (Button button in canvasPauseButtons)
            {
                button.enabled = false;
            }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = false;
        }

    }

    public void ResumeButton()
    {
        isGamePaused = false;
        Debug.Log("Pause is " + isGamePaused);
        Time.timeScale = 1;

        canvasPause.SetActive(false);
        foreach (Button button in canvasPauseButtons)
        {
            button.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }

    public void OptionsButton()
    {
        canvasPause.SetActive(false);
        canvasOptions.SetActive(true);
    }

    public void QuitButton()
    {
        Application.Quit();
    }

}
