using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtonFunctions : MonoBehaviour
{
    [SerializeField]
    Image fadeColor;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NewGameButton()
    {
        StartCoroutine(FadeImageIn(fadeColor, 1.5f));
    }

    private IEnumerator FadeImageIn(Image image, float duration)
    {
        Color color = image.color;
        color.a = 0f;
        image.color = color;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float alpha = Mathf.Clamp01(elapsedTime / duration);
            color.a = alpha;
            image.color = color;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure it's fully opaque at the end
        color.a = 1f;
        image.color = color;
        LoadScene();
    }

    public void LoadScene()
    {
        SceneManager.LoadScene("Hero Select");
    }
}
