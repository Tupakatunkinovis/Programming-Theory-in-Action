using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{

    public void Play()
    {
        Debug.Log("LoadScene 1");
        SceneManager.LoadScene(1);
    }

    public void Exit()
    {
        Application.Quit();
    }



}
