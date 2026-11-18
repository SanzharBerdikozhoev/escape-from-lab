using UnityEngine;

// The scaling module lying in the world: [E] fits it to PRISMA, from then on PRISMA can resize.
public class PrismaModule : MonoBehaviour, IUsable
{
    [SerializeField] InfoCard card;   // optional: explains the mouse wheel once the module is fitted

    public string Hint => "Take module";

    public void Use()
    {
        Camera.main.GetComponent<Prisma>().EnableScaling();
        if (card != null)
            card.Show();
        Destroy(gameObject);
    }
}
