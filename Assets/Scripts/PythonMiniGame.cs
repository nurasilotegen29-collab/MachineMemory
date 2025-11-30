using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PythonMiniGame : MonoBehaviour
{
    [SerializeField] private TMP_InputField codeInput;
    [SerializeField] private GameObject successPanel; // ResultPanel
    [SerializeField] private TextMeshProUGUI successText;

    private bool solved = false;

    // Ожидаемый ответ
    private string correctAnswer = "def solve(x):\n    return x*x";

    void Start()
    {
        if (successPanel != null)
            successPanel.SetActive(false);
    }

    public void CheckAnswer()
    {
        string userCode = codeInput.text.Trim().Replace("\r", "");

        if (userCode == correctAnswer.Replace("\r", ""))
        {
            solved = true;

            successText.text = "Задача решена!\nНажмите Enter...";
            successPanel.SetActive(true);
        }
        else
        {
            successText.text = "Ошибка! Попробуйте ещё.";
            successPanel.SetActive(true);
        }
    }

    void Update()
    {
        if (solved && Input.GetKeyDown(KeyCode.Return))
        {
            PlayerMemory.completedMemory = true;
            SceneManager.LoadScene("MainScene"); // имя твоей главной сцены
        }
    }
}
