using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MARS_QuizManager : MonoBehaviour
{
    public GameObject quizPanel;
    public TMP_Text quizText;

    public Button[] answerButtons;
    public TMP_Text[] answerTexts;

    public Button continueButton;
    public TMP_Text continueButtonText;

    public GameObject guidePanel;
    public TMP_Text guideText;

    public MARS_StartMenu startMenu;

    private int questionIndex = 0;
    private int score = 0;
    private bool quizFinished = false;

    private string[] questions =
{
    "1. Какая температура на Марсе?",
    "2. Какого цвета Солнце видится с Марса?",
    "3. Сколько спутников у Марса?",
    "4. Посещали ли люди планету?",
    "5. Есть ли жизнь на Марсе?"
};

private string[,] answers =
{
    { "Больше 100 градусов", "Меньше 100 градусов", "Минусовая, до 100 градусов", "Около нуля" },
    { "Жёлтый", "Красный", "Синий", "Зелёный" },
    { "Один", "Два", "Три", "Ни одного" },
    { "Да", "Нет", "Посещали только спутники", "Посещали только животные" },
    { "Да", "Нет", "Когда-то была", "Неизвестно" }
};

private int[] correctAnswers = { 2, 2, 1, 1, 1 };

    void Start()
    {
        quizPanel.SetActive(false);
        continueButton.gameObject.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => SelectAnswer(index));
        }

        continueButton.onClick.AddListener(NextQuestion);
    }

    public void StartQuiz()
    {
        questionIndex = 0;
        score = 0;
        quizFinished = false;

        guidePanel.SetActive(false);
        quizPanel.SetActive(true);

        ShowQuestion();
    }

    private void ShowQuestion()
{
    quizText.text = questions[questionIndex];

    for (int i = 0; i < answerButtons.Length; i++)
    {
        if (questionIndex == 4 && i == 3)
        {
            answerButtons[i].gameObject.SetActive(false);
            continue;
        }

        answerButtons[i].gameObject.SetActive(true);
        answerTexts[i].text = answers[questionIndex, i];
    }

    continueButton.gameObject.SetActive(false);
}

    private void SelectAnswer(int answerIndex)
    {
        if (quizFinished) return;

        if (answerIndex == correctAnswers[questionIndex])
            score++;

        for (int i = 0; i < answerButtons.Length; i++)
            answerButtons[i].gameObject.SetActive(false);

        if (questionIndex == 4)
        {
            quizFinished = true;
            quizText.text = "Викторина завершена! Твой результат: " + score + " из 5";
            continueButtonText.text = "ПОСМОТРЕТЬ РЕЗУЛЬТАТ";
        }
        else
        {
            quizText.text = "Ответ принят!";
            continueButtonText.text = "СЛЕДУЮЩИЙ ВОПРОС";
        }

        continueButton.gameObject.SetActive(true);
    }

    private void NextQuestion()
    {
        if (quizFinished)
        {
            ShowFinalResult();
            return;
        }

        questionIndex++;
        ShowQuestion();
    }

    private void ShowFinalResult()
{
    quizPanel.SetActive(false);
    guidePanel.SetActive(true);

    if (score == 5)
    {
        guideText.text =
            "Это невероятный успех нашего с тобой исследования Марса! Твои знания помогут человечеству узнать больше о нашей Солнечной системе.";
    }
    else if (score >= 3)
    {
        guideText.text =
            "Спасибо, наш юный исследователь! Твоих знаний уже достаточно, чтобы помочь учёным организовать новую миссию по исследованию планеты.";
    }
    else
    {
        guideText.text =
            "Спасибо, юный друг! Думаю, нам стоит ещё раз посетить планету, чтобы узнать немного больше.";
    }

    guideText.text +=
        "\n\nНу что ж, отправимся в новое приключение.";

    if (startMenu != null)
    {
        startMenu.ShowFinalButton();
    }
    else
    {
        Debug.LogError("Не назначен MARS_StartMenu в MARS_QuizManager!");
    }
}
}