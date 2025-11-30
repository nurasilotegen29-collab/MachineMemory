
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public GameObject page1;
    public GameObject page2;

    public void GoToPage2()
    {
        page1.SetActive(false);
        page2.SetActive(true);
    }

    public void GoToPage1()
    {
        page2.SetActive(false);
        page1.SetActive(true);
    }

    public void StartMission1()
    {
        PlayerPrefs.SetInt("LastMission", 1);
        SceneManager.LoadScene("Mission_01");
    }

    public void StartMission2()
    {
        PlayerPrefs.SetInt("LastMission", 2);
        SceneManager.LoadScene("Mission_02");
    }

    public void StartMission3()
    {
        PlayerPrefs.SetInt("LastMission", 3);
        SceneManager.LoadScene("Mission_03");
    }

    public void ContinueGame()
    {
        int last = PlayerPrefs.GetInt("LastMission", 1);

        if (last == 1) SceneManager.LoadScene("Mission_01");
        if (last == 2) SceneManager.LoadScene("Mission_02");
        if (last == 3) SceneManager.LoadScene("Mission_03");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}

