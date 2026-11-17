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
        // The count itself is not capped: with more plates than plateCount, releasing one of
        // them must not drop the power while enough others are still pressed.
        pressedPlates = Mathf.Max(pressedPlates, 0);
        float power = (float)Mathf.Min(pressedPlates, plateCount) / plateCount;
        mainFan.SetPower(power);
    }
}
