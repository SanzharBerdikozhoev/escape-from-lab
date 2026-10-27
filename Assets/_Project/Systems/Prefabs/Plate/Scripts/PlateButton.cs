using UnityEngine;

public class PlateButton : MonoBehaviour
{
    [SerializeField] bool isPressed = false;
    [SerializeField] float pressedDistance = 0.08f;
    [SerializeField] float speed = 0.3f;

    Vector3 releasedPosition;
    Vector3 pressedPosition;

    void Start()
    {
        releasedPosition = transform.position;
        pressedPosition = releasedPosition - transform.up * pressedDistance;
    }

    void Update()
    {
        Vector3 target = isPressed ? pressedPosition : releasedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    public void Press() => isPressed = true;

    public void Release() => isPressed = false;
}
