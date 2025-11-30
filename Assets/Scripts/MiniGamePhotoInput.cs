using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MiniGamePhotoInput : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_InputField answerInput;   // Поле ввода
    [SerializeField] private GameObject resultPanel;       // Панель результата
    [SerializeField] private TextMeshProUGUI resultText;   // Текст результата

    [Header("Правильный ответ")]
    [SerializeField] private string correctAnswer = "Medeu City";  // сюда пиши правильное слово

    private bool solved = false;

    private void Start()
    {
        resultPanel.SetActive(false);
        answerInput.text = "";
    }

    private void Update()
    {
        // Игрок нажал Enter
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (!solved)
                CheckAnswer();
            else
            {
                // Возврат в основную сцену
                PlayerMemory.completedMemory = true;
                SceneManager.LoadScene("MainScene");
            }
        }
    }

    void CheckAnswer()
    {
        string userAnswer = answerInput.text.Trim().ToLower();

        if (userAnswer == correctAnswer.ToLower())
        {
            solved = true;
            resultText.text = "Правильно!\nЧасть памяти восстановлена.\nНажмите Enter...";
        }
        else
        {
            resultText.text = "Неправильно!\nПопробуй ещё раз.";
        }

        resultPanel.SetActive(true);
    }
}
