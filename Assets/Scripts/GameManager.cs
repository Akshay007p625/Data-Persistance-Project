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




    public void StartNew()
    {
        SceneManager.LoadScene(1);
        //MainManagerMenu.Instance.LoadNameAndScore();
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
}
