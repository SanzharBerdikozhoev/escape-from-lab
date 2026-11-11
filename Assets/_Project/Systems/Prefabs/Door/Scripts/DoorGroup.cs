using UnityEngine;

public class DoorGroup : MonoBehaviour
{
    [SerializeField] bool isOpen = false;
    [SerializeField] DoorLamp lamp;   // лампа над дверью (можно оставить пустым)

    bool wasOpen;

    void Start() => Apply();

    void Update()
    {
        if (isOpen != wasOpen)
            Apply();
    }

    void Apply()
    {
        wasOpen = isOpen;

        foreach (Door leaf in GetComponentsInChildren<Door>())
        {
            if (isOpen)
                leaf.Open();
            else
                leaf.Close();
        }

        // Лампа: зелёная, когда открыто, красная, когда закрыто.
        if (lamp != null)
        {
            if (isOpen)
                lamp.SetOpen();
            else
                lamp.SetClosed();
        }
    }

    public void Open() => isOpen = true;

    public void Close() => isOpen = false;
}
