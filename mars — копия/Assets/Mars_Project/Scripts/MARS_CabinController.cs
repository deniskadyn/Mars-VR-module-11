using UnityEngine;

public class MARS_CabinController : MonoBehaviour
{
    [Header("Стекло кабины")]
    public GameObject frontGlass;
    public GameObject sideGlass;
    public GameObject sideGlass1;
    public GameObject sideGlass2;

    [Header("Корпус кабины")]
    public GameObject cabinBody;

    private bool isClosed = false;

    public void CloseCabin()
    {
        if (isClosed) return;

        frontGlass.SetActive(false);
        sideGlass.SetActive(false);
        sideGlass1.SetActive(false);
        sideGlass2.SetActive(false);
        cabinBody.SetActive(false);

        isClosed = true;
    }

    public void OpenCabin()
    {
        if (!isClosed) return;

        frontGlass.SetActive(true);
        sideGlass.SetActive(true);
        sideGlass1.SetActive(true);
        sideGlass2.SetActive(true);
        cabinBody.SetActive(true);

        isClosed = false;
    }
}