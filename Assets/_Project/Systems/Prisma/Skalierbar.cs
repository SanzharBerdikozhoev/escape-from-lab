using UnityEngine;

// Objekt kann in 3 Größenstufen skaliert werden: S (0,5×), M (1×), L (2×).
// Die Masse wächst mit dem Volumen, also mit f³.
// Wird später von PRISMA (Sanzhar) benutzt, bis dahin vom PrismaPlatzhalter.
[RequireComponent(typeof(Rigidbody))]
public class Skalierbar : MonoBehaviour
{
    public float basisMasse = 5f;              // Masse bei Größe M (kg)
    [Range(0, 2)] public int startStufe = 1;   // 0 = S, 1 = M, 2 = L

    static readonly float[] faktoren = { 0.5f, 1f, 2f };
    static readonly string[] namen = { "S", "M", "L" };

    public int Stufe { get; private set; }
    public string StufenName => namen[Stufe];

    Vector3 basisGroesse;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        basisGroesse = transform.localScale;   // Größe im Editor = Größe M
        Stufe = 1;
        SetzeStufe(startStufe);
    }

    public void Groesser() { SetzeStufe(Stufe + 1); }
    public void Kleiner()  { SetzeStufe(Stufe - 1); }

    void SetzeStufe(int neueStufe)
    {
        Stufe = Mathf.Clamp(neueStufe, 0, faktoren.Length - 1);
        float f = faktoren[Stufe];

        Vector3 alteGroesse = transform.localScale;

        // Skalierungsmatrix: alle drei Achsen mit demselben Faktor f
        transform.localScale = basisGroesse * f;

        // Skaliert wird um den Mittelpunkt → beim Vergrößern würde die Kiste
        // im Boden stecken. Deshalb um die halbe Höhendifferenz anheben.
        float dy = (transform.localScale.y - alteGroesse.y) * 0.5f;
        if (dy > 0f) transform.position += Vector3.up * dy;

        // Masse ~ Volumen ~ f³  (Determinante der Skalierungsmatrix)
        rb.mass = basisMasse * f * f * f;
        rb.WakeUp();
    }
}
