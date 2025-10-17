using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static bool GameIsPaused = false;
    [SerializeField] GameObject pauseMenu;
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(GameIsPaused )
            {
                ResumeGame();
                GameIsPaused = !GameIsPaused;
            }
            else
            {
                PauseGame();
                GameIsPaused = !GameIsPaused;
            }
        }
    }

    void ResumeGame()
    {

        if (pauseMenu != null)
        {
            StartCoroutine("CloseMenu");
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    void PauseGame()
    {
        Time.timeScale = 0;
        if(pauseMenu != null)
        {
            StartCoroutine("OpenMenu");
        }
    }

    IEnumerator OpenMenu()
    {

        float menuScale = 0;
        float rotation = 90;
        pauseMenu.transform.localScale = new Vector3(1, 1, 1);
        pauseMenu.transform.eulerAngles = new Vector3(0f, rotation, 0f);
        pauseMenu.SetActive(true);
        
        while (menuScale < 1)
        {
            menuScale += Time.unscaledDeltaTime*4;
            pauseMenu.transform.eulerAngles = new Vector3(0, rotation*(1-menuScale), 0f);
            //pauseMenu.transform.localScale = new Vector3(menuScale, menuScale, menuScale);
            yield return null;
        }
        pauseMenu.transform.eulerAngles = new Vector3(0, 0, 0);

    }
    IEnumerator CloseMenu()
    {
        float menuScale = 1;
        float rotation = 90;
        pauseMenu.transform.eulerAngles = new Vector3(0f, 0f, 0f);
        while (menuScale > 0)
        {
            menuScale -= Time.unscaledDeltaTime*4;
            pauseMenu.transform.eulerAngles = new Vector3(0, rotation * (-menuScale+1), 0f);
            //pauseMenu.transform.localScale = new Vector3(menuScale, menuScale, menuScale);
            yield return null;
        }
        pauseMenu.transform.eulerAngles = new Vector3(0, 90, 0);
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
        
    }
}
