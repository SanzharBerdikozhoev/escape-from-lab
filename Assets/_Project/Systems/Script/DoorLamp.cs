using UnityEngine;

public class DoorLamp : MonoBehaviour
{
    [SerializeField] Light lamp;    
    [SerializeField] Renderer strip;
    [SerializeField] Color closedColor = new Color(1f, 0.23f, 0.18f);
    [SerializeField] Color openColor = new Color(0.2f, 1f, 0.35f);
    [SerializeField] float glow = 3f;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    MaterialPropertyBlock block;

    void Awake() => block = new MaterialPropertyBlock();

    public void SetOpen() => Apply(true);

    public void SetClosed() => Apply(false);

    void Apply(bool open)
    {
        Color color = open ? openColor : closedColor;

        if (lamp != null)
            lamp.color = color;

        if (strip != null)
        {
            strip.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            block.SetColor(EmissionColorId, color * glow);
            strip.SetPropertyBlock(block);
        }
    }
}
