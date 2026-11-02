using UnityEngine;

// A frozen sample: its size is locked, so resize beams refuse it. Added by a Freezer; no thaw yet.
public class Frost : MonoBehaviour
{
    static readonly Color tint = new Color(0.55f, 0.8f, 1f);
    static readonly int baseColor = Shader.PropertyToID("_BaseColor");

    void Start()
    {
        // Property block, not the material: the cube shares its material with every other cube.
        Renderer view = GetComponent<Renderer>();
        if (view == null) return;

        var block = new MaterialPropertyBlock();
        view.GetPropertyBlock(block);
        block.SetColor(baseColor, tint);
        view.SetPropertyBlock(block);
    }
}
