using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public Button startButton;
    public Button logoutButton;
    PlayerManager playerManager;

    void Start()
    {
        playerManager = PlayerManager.Instance;
        
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClick);
        }
        if (logoutButton != null)
        {
            logoutButton.onClick.AddListener(OnLogoutButtonClick);
        }
    }

    void OnStartButtonClick()
    {
        SceneManager.LoadScene($"Stage" + playerManager.data.stage, LoadSceneMode.Single);
    }

    void OnLogoutButtonClick()
    {
        SceneManager.LoadScene("ConnexionScene");
    }
}
