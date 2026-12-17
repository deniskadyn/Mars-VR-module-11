using UnityEngine;
using UnityEngine.EventSystems;

public class MARS_LeverInteraction : MonoBehaviour, IPointerClickHandler
{
    public float rotationAngle = 45f;

    private bool isActivated = false;
    private Quaternion startRotation;

    public bool IsActivated
    {
        get { return isActivated; }
    }

    void Start()
    {
        startRotation = transform.localRotation;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ActivateLever();
    }

    public void ActivateLever()
    {
        isActivated = !isActivated;

        float angle = isActivated ? rotationAngle : 0f;

        transform.localRotation =
            startRotation * Quaternion.Euler(angle, 0f, 0f);
    }
}