using UnityEngine;

public class FanPlateController : MonoBehaviour
{
    [SerializeField] MainFan mainFan;
    [SerializeField] int plateCount = 2;

    int pressedPlates;
    void Start()
    {
        // UpdateFan();
    }

    public void OnPlatePressed()
    {
        pressedPlates++;
        UpdateFan();
    }

    public void OnPlateReleased()
    {
        pressedPlates--;
        UpdateFan();
    }

    void UpdateFan()
    {
        pressedPlates = Mathf.Clamp(pressedPlates, 0, plateCount);
        float power = (float)pressedPlates / plateCount;
        mainFan.SetPower(power);
    }
}
