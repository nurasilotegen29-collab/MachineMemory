using UnityEngine;
using UnityEngine.SceneManagement;

public class ComputerTerminal : MonoBehaviour
{
    [SerializeField] private GameObject pressEnterHint;
    [SerializeField] private string miniGameSceneName = "PythonMiniGame";

    private bool playerInside = false;

    private void Start()
    {
        if (pressEnterHint != null)
            pressEnterHint.SetActive(false);
    }

    private void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.Return)) // Enter
        {
            SceneManager.LoadScene(miniGameSceneName);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            if (pressEnterHint != null)
                pressEnterHint.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            if (pressEnterHint != null)
                pressEnterHint.SetActive(false);
        }
    }
}
