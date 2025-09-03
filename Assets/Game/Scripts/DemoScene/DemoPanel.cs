using System.Collections;
using UnityEngine;

public class DemoPanel : MonoBehaviour
{
    [SerializeField] GameObject textPanel;
    [SerializeField] GameObject buttonPanel;

    private void Start()
    {
        StartCoroutine(StartScene());
    }

    IEnumerator StartScene()
    {
        yield return new WaitForSeconds(4.5f);
        textPanel.SetActive(true);
        yield return new WaitForSeconds(2.5f);
        buttonPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }    

    public void QuitGame()
    {
        Application.Quit();
    }
}
