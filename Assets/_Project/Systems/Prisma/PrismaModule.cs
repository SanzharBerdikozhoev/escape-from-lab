using UnityEngine;

// The scaling module lying in the world: [E] fits it to PRISMA, from then on PRISMA can resize.
public class PrismaModule : MonoBehaviour, IUsable
{
    public string Hint => "Take module";

    public void Use()
    {
        Camera.main.GetComponent<Prisma>().EnableScaling();
        Destroy(gameObject);
    }
}
