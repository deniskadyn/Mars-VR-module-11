using UnityEngine;
using TMPro;

public class MARS_RoverInteraction : MonoBehaviour
{
    public GameObject infoPanel;
    public TMP_Text infoText;

    private void OnTriggerEnter(Collider other)
    {
        MARS_PlayerController player =
            other.GetComponentInParent<MARS_PlayerController>();

        if (player != null)
        {
            player.SetRoverNearby(true);

            infoPanel.SetActive(true);

            infoText.text =
                "МАРСОХОД CURIOSITY\n\n" +
                "Curiosity — исследовательский марсоход NASA. Он совершил посадку на Марс в 2012 году.\n\n" +
                "Он изучает горные породы, анализирует грунт и исследует, существовали ли на Марсе условия, пригодные для жизни.\n\n" +
                "Нажми E, чтобы взаимодействовать с марсоходом.";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        MARS_PlayerController player =
            other.GetComponentInParent<MARS_PlayerController>();

        if (player != null)
        {
            player.SetRoverNearby(false);

            infoPanel.SetActive(false);
        }
    }
}