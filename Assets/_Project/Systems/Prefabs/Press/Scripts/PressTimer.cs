using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Press))]
public class PressTimer : MonoBehaviour
{
    [SerializeField] float downDuration = 1.5f;
    [SerializeField] float upDuration = 3f;
    [SerializeField] float warningTime = 1f;
    [SerializeField] UnityEvent onWarning;

    Press press;
    float timer;
    bool isDown;
    bool warned;

    void Start()
    {
        press = GetComponent<Press>();
        press.Lift();
    }

    void Update()
    {
        timer += Time.deltaTime;

        float duration = isDown ? downDuration : upDuration;

        if (!isDown && !warned && timer >= duration - warningTime)
        {
            warned = true;
            onWarning.Invoke();
        }

        if (timer < duration)
            return;

        timer = 0f;
        warned = false;
        isDown = !isDown;

        if (isDown)
            press.PressDown();
        else
            press.Lift();
    }
}
