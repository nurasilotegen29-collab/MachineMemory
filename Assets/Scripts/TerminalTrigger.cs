using UnityEngine;

public class TerminalTrigger : MonoBehaviour
{
    public GameObject uiPanel;  // Терминал UI (E бас деген хабарлама)

    bool isNearTerminal = false;

    void Update()
    {
        if (isNearTerminal && Input.GetKeyDown(KeyCode.E))
        {
            uiPanel.SetActive(true); // Терезені ашу
            Time.timeScale = 0f;     // Ойын пауза
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Terminal"))
        {
            isNearTerminal = true;
            uiPanel.SetActive(true); // “Press E” шығару
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Terminal"))
        {
            isNearTerminal = false;
            uiPanel.SetActive(false);
        }
    }
}
