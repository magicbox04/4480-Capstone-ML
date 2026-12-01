using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    public TextMeshProUGUI leaderboardText;

    public GameObject LeaderBoardPannel;
    

    public void ShowLeaderboard()
    {
        LeaderBoardPannel.SetActive(true);
    }

    public void HideLeaderboard()
    {
        LeaderBoardPannel.SetActive(false);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {

        Application.Quit();
    }
}
