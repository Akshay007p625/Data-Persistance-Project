using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(1000)]

public class GameManager : MonoBehaviour
{
    public TMP_InputField usernameField;
    public TextMeshProUGUI bestScoreText;

    private void Start()
    {
        if (MainManagerMenu.Instance != null)
        {
            bestScoreText.text = "Best Score : " + MainManagerMenu.Instance.bestUsername + " : " + MainManagerMenu.Instance.bestScore;
        }
        else
        {
            bestScoreText.text = "Best Score : None yet";
        }
    }

    public void StartNew()
    {
        SceneManager.LoadScene(1);
        
    }

    public void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    public void ReadStringInput()
    {
        if (usernameField.text != null)
        {
            MainManagerMenu.Instance.SetUsername(usernameField.text);
        }
    }
    
    public void ResetHighScoreButton()
    {
        if(MainManagerMenu.Instance != null)
        {
            MainManagerMenu.Instance.ResetHighScore();

            if(bestScoreText != null)
            {
                bestScoreText.text = "Best Score : None yet";
            }
        }
    }
}
