using TMPro;
using UnityEngine;

public class PrismaCubeText : MonoBehaviour
{
    [SerializeField] string cubeSymbol = "S";

    void Awake() => Apply();

    void OnValidate() => Apply();

    void Apply()
    {
        TMP_Text[] texts = GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            text.text = cubeSymbol;
        }
    }
}
