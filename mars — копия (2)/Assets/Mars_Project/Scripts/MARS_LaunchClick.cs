using UnityEngine;
using System.Collections;

public class MARS_LaunchClick : MonoBehaviour
{
    private bool isMoving = false;

    [Header("Научная миссия")]
    public MARS_ScienceMission scienceMission;
    [Header("Управление кабиной")]
    public MARS_CabinController cabinController;

    [Header("Поверхность Марса")]
    public Terrain marsTerrain;

    public void Launch()
    {
        if (!isMoving)
        {
            StartCoroutine(LaunchRover());
        }
    }

    private IEnumerator LaunchRover()
    {
        if (marsTerrain == null)
        {
            Debug.LogError("Не назначен Terrain Марса!");
            yield break;
        }

        isMoving = true;
        if (cabinController != null)
{
    cabinController.CloseCabin();
}

        Transform rover = transform.parent.parent;

        Vector3 startPosition = rover.position;
        float heightOffset = startPosition.y -
            marsTerrain.SampleHeight(startPosition) -
            marsTerrain.transform.position.y;

        float duration = 5f;
        float elapsed = 0f;
        float distance = 3f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            Vector3 newPosition = startPosition;
            newPosition.z = startPosition.z - distance * progress;

            float groundHeight =
                marsTerrain.SampleHeight(newPosition) +
                marsTerrain.transform.position.y;

            newPosition.y = groundHeight + heightOffset;

            rover.position = newPosition;

            yield return null;
        }

        if (scienceMission != null)
        {
            scienceMission.ShowMissionButtons();
        }
        else
        {
            Debug.LogError("Не назначен MARS_ScienceMission!");
        }
    }
}