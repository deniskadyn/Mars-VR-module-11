using UnityEngine;
using TMPro;

public class MARS_StartMenu : MonoBehaviour
{
    [Header("Основная панель")]
    public GameObject startPanel;
    public GameObject guidePanel;
    public TMP_Text guideText;

    [Header("Универсальная кнопка")]
    public GameObject continueButton;
    public TMP_Text continueButtonText;

    [Header("Научная миссия")]
    public MARS_ScienceMission scienceMission;

    [Header("Викторина")]
    public MARS_QuizManager quizManager;

    private int dialogueStep = 0;
    private AudioSource greetingAudio;
    private AudioSource atmosphereAudio;
    private AudioSource moonsAudio;
    private AudioSource sunsetAudio;
    private AudioSource roverAudio;
    private AudioSource dispatcherAudio;
    private AudioSource quizIntroAudio;
    private AudioSource nextAdventureAudio;
    private bool returnMode = false;
    private bool quizIntroMode = false;
    private bool finalMode = false;

    private Vector2 originalButtonSize;

    void Start()
    {
        AudioSource[] audioSources = GetComponents<AudioSource>();
        greetingAudio = audioSources[0];
        atmosphereAudio = audioSources[1];
        moonsAudio = audioSources [2];
        sunsetAudio = audioSources[3];
        roverAudio = audioSources[4];
        dispatcherAudio = audioSources[5];
        quizIntroAudio = audioSources[6];
        nextAdventureAudio = audioSources[7];
        if (continueButton != null)
        {
            RectTransform rect = continueButton.GetComponent<RectTransform>();

            if (rect != null)
                originalButtonSize = rect.sizeDelta;
        }
    }

    public void StartJourney()
    {
        startPanel.SetActive(false);
        guidePanel.SetActive(true);
        greetingAudio.Play();

        dialogueStep = 0;
        returnMode = false;
        quizIntroMode = false;
        finalMode = false;

        continueButton.SetActive(true);
        continueButtonText.text = "ПРОДОЛЖИТЬ";

        continueButton.GetComponent<RectTransform>().sizeDelta =
            originalButtonSize;

        guideText.text =
    "Сегодня, дорогой исследователь, ты познакомишься с четвёртой планетой от Солнца — Марсом, у которого есть два спутника: Фобос и Деймос. Ступи на планету.";

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinueJourney()
    {
        if (finalMode)
        {
            finalMode = false;
            returnMode = false;
            quizIntroMode = false;
            dialogueStep = 0;

            guidePanel.SetActive(false);
            startPanel.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            nextAdventureAudio.Stop();
            nextAdventureAudio.Play();

            return;
        }

        if (returnMode)
        {
            if (scienceMission != null)
            {
                scienceMission.ReturnToBase();
            }

            returnMode = false;
            quizIntroMode = true;

            guidePanel.SetActive(true);

            guideText.text =
    "Ну вот и закончилось наше исследование Марса, давай закрепим полученные знания.";
    quizIntroAudio.Stop();
    quizIntroAudio.Play();

            continueButton.SetActive(true);
            continueButtonText.text = "НАЧАТЬ ВИКТОРИНУ";

            continueButton.GetComponent<RectTransform>().sizeDelta =
                originalButtonSize;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            return;
        }

        if (quizIntroMode)
        {
            quizIntroMode = false;
            guidePanel.SetActive(false);

            if (quizManager != null)
            {
                quizManager.StartQuiz();
            }
            else
            {
                Debug.LogError("Не назначен MARS_QuizManager!");
            }

            return;
        }

        dialogueStep++;

        if (dialogueStep == 1)
        {
            greetingAudio.Stop();
            atmosphereAudio.Play();
            guideText.text =
    "Ходят легенды, что когда-то Марс был обитаем, как и Земля сегодня. Однако много миллиардов лет назад произошла катастрофа, которая превратила планету в безжизненный мир. Пока люди спорят об этом, учёные продолжают искать доказательства и исследуют планету. На сегодняшний день давление на Марсе более чем в 150 раз ниже земного, а температура колеблется от -89 до -31 градуса по Цельсию. Атмосфера Марса сильно разрежена, и в совокупности все эти факторы делают планету непригодной для жизни человека.";
        }
        else if (dialogueStep == 2)
        {
            atmosphereAudio.Stop();
            sunsetAudio.Play();
            guideText.text =
    "На Земле небо голубое, а закаты красные. На Марсе всё наоборот. В марсианской атмосфере преобладают крупные частицы пыли, которые вызывают рассеяние Ми: они отфильтровывают красный свет от солнечных лучей и пропускают к глазам только синий, поэтому на Марсе Солнце кажется синим.";
        }
        else if (dialogueStep == 3)


{
    sunsetAudio.Stop();
    moonsAudio.Play();
            guideText.text =
    "Фобос с каждым годом приближается к планете и в конце концов разрушится под действием притяжения или столкновения с планетой, что, по теории учёных, придаст Марсу кольца, как у Сатурна.";
        }
        else if (dialogueStep == 4)
        {
            moonsAudio.Stop();
            roverAudio.Play();
            guideText.text =
    "Марсоход «Кьюриосити» приземлился на планету в 2012 году и до сих пор продолжает её исследование. Давай познакомимся с ним поближе — подойди к нему.";
        }
        else
        {
            guidePanel.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void HideContinueButton()
    {
        continueButton.SetActive(false);
    }

    public void ShowReturnButton()
    {
        returnMode = true;

        continueButton.SetActive(true);
        continueButtonText.text =
            "ВЕРНУТЬСЯ В ИССЛЕДОВАТЕЛЬСКИЙ ЦЕНТР";

        RectTransform rect =
            continueButton.GetComponent<RectTransform>();

        rect.sizeDelta = new Vector2(480f, 75f);
    }

    public void ShowFinalButton()
    {
        finalMode = true;

        guidePanel.SetActive(true);
        continueButton.SetActive(true);

        continueButtonText.text = "НОВОЕ ПРИКЛЮЧЕНИЕ";

        continueButton.GetComponent<RectTransform>().sizeDelta =
            originalButtonSize;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}