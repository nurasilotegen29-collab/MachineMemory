using System.Collections;
using UnityEngine;
using UnityEngine.UI; // если используешь обычный UI Text

public class MetaTalisman : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pressEHint;        // подсказка "Нажмите E"
    [SerializeField] private GameObject achievementPanel;  // панель с текстом достижения
    [SerializeField] private Text achievementTextUI;       // сам текст внутри панели

    [Header("Настройки")]
    [SerializeField] private string achievementText = "Получено достижение:\n\"На шаг ближе к истине\"";
    [SerializeField] private float showTime = 3f;          // сколько секунд показывать

    private bool playerInside = false;
    private bool collected = false;

    private void Start()
    {
        if (pressEHint != null)
            pressEHint.SetActive(false);

        if (achievementPanel != null)
            achievementPanel.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || collected) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    private void Collect()
    {
        collected = true;

        // показать панель достижения
        if (achievementPanel != null)
        {
            achievementPanel.SetActive(true);

            if (achievementTextUI != null)
                achievementTextUI.text = achievementText;

            // спрятать через несколько секунд
            StartCoroutine(HideAchievementAfterDelay());
        }

        // спрятать подсказку "E"
        if (pressEHint != null)
            pressEHint.SetActive(false);

        // удалить талисман из мира
        Destroy(gameObject);
    }

    private IEnumerator HideAchievementAfterDelay()
    {
        yield return new WaitForSeconds(showTime);

        if (achievementPanel != null)
            achievementPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;

        if (pressEHint != null && !collected)
            pressEHint.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        if (pressEHint != null)
            pressEHint.SetActive(false);
    }
}
