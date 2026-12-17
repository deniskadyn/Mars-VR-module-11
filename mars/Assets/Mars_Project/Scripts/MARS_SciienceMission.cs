using UnityEngine;
using TMPro;

public class MARS_ScienceMission : MonoBehaviour
{
    [Header("Панель сообщений")]
    public GameObject guidePanel;
    public TMP_Text guideText;

    [Header("Кнопки научной миссии")]
    public GameObject photoButton;
    public GameObject soilButton;
    public GameObject sendDataButton;

    [Header("Открытие кабины")]
    public GameObject openCabinButton;
    public MARS_CabinController cabinController;

    [Header("Универсальная кнопка")]
    public MARS_StartMenu startMenu;
    [Header("Голос диспетчера")]
    public AudioSource dispatcherAudio;

    [Header("Телепортация")]
    public Transform player;
    public Transform returnPoint;

    private bool photoTaken = false;
    private bool soilCollected = false;
    private bool dataSent = false;
    private bool cabinOpenedForMission = false;

    public void ShowMissionButtons()
    {
        cabinOpenedForMission = false;

        guidePanel.SetActive(true);

        guideText.text =
            "Марсоход остановился!\n\n" +
            "Теперь открой кабину, чтобы получить доступ к научному оборудованию.";

        openCabinButton.SetActive(true);

        photoButton.SetActive(false);
        soilButton.SetActive(false);
        sendDataButton.SetActive(false);

        startMenu.HideContinueButton();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OpenCabinForMission()
    {
        if (cabinController == null)
        {
            Debug.LogError("Не назначен контроллер кабины!");
            return;
        }

        cabinController.OpenCabin();
        cabinOpenedForMission = true;

        openCabinButton.SetActive(false);

        guideText.text =
            "Кабина открыта!\n\n" +
            "Теперь сделай фотографию поверхности Марса и собери образец грунта.";

        photoButton.SetActive(true);
        soilButton.SetActive(true);
        sendDataButton.SetActive(false);
    }

    public void TakePhoto()
    {
        if (!cabinOpenedForMission || photoTaken || dataSent)
            return;

        photoTaken = true;

        ShowMessage(
            "Фотография поверхности Марса получена!\n\n" +
            "На снимке обнаружены следы древних геологических процессов."
        );

        UpdateSendButton();
    }

    public void CollectSoil()
    {
        if (!cabinOpenedForMission || soilCollected || dataSent)
            return;

        soilCollected = true;

        ShowMessage(
            "Образец марсианского грунта собран!\n\n" +
            "Материал готов к научному анализу."
        );

        UpdateSendButton();
    }

    private void UpdateSendButton()
    {
        if (photoTaken && soilCollected)
        {
            sendDataButton.SetActive(true);

            guideText.text =
    "Информация получена, отправить в командный центр";
        }
    }

    public void SendData()
    {
        if (dataSent)
            return;

        if (!photoTaken || !soilCollected)
        {
            ShowMessage(
                "Сначала сделай фотографию и собери образец грунта!"
            );
            return;
        }

        dataSent = true;
        AudioSource audio = GetComponent<AudioSource>();

if (audio != null)
{
    audio.Stop();
    audio.Play();
}

        photoButton.SetActive(false);
        soilButton.SetActive(false);
        sendDataButton.SetActive(false);
        openCabinButton.SetActive(false);

        ShowMessage(
    "Необходимые данные направлены на Землю и помогут учёным в исследовании планеты. В настоящий момент на Марсе трудятся уже около 15 марсоходов, и их число будет расти. Также в планах учёных — запустить ракету с первой группой астронавтов на Марс. Возможно, к тому времени ты уже вырастешь и тоже будешь в их рядах. Ну а пока давай воспользуемся телепортом и вернёмся назад."
);

        startMenu.ShowReturnButton();
    }

    public void ReturnToBase()
    {
        if (player == null || returnPoint == null)
        {
            Debug.LogError("Не назначен игрок или точка возвращения!");


return;
        }

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.position = returnPoint.position;
        player.rotation = returnPoint.rotation;

        if (controller != null)
            controller.enabled = true;

        guidePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void ShowMessage(string message)
    {
        guidePanel.SetActive(true);
        guideText.text = message;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}