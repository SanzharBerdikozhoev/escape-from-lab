using UnityEngine;

public class DoorGroup : MonoBehaviour
{
    [SerializeField] bool isOpen = false;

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
    }

    public void Open() => isOpen = true;

    public void Close() => isOpen = false;
}
