using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class CryoWakeUp : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Behaviour[] disabledWhileWaking;
    [SerializeField] GameObject[] hiddenWhileWaking;
    [SerializeField] Volume blurVolume;
    [SerializeField] Graphic eyelids;

    [SerializeField] float darkDuration = 1.5f;
    [SerializeField] float clearVisionDuration = 5f;

    [SerializeField] Vector3 startHeadTilt = new Vector3(14f, 0f, 9f);

    [SerializeField] IntroSequence intro;   // optional: the intro (black screen and voice) comes first, then the eyes open

    static readonly int openId = Shader.PropertyToID("_Open");

    Material eyelidMaterial;

    void Start()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            Finish();
            return;
        }

        eyelidMaterial = Instantiate(eyelids.material);
        eyelids.material = eyelidMaterial;

        SetControls(false);
        StartCoroutine(WakeUp());
    }

    IEnumerator WakeUp()
    {
        Transform head = player.cameraTransform;
        Quaternion tilted = Quaternion.Euler(startHeadTilt);

        head.localRotation = tilted;
        blurVolume.weight = 1f;
        SetEyes(0f);

        // The intro runs on the HUD, so the HUD may only be hidden once the intro is over.
        // The intro hands the controls back when it ends; they stay off until the eyes are open.
        if (intro != null)
        {
            yield return new WaitUntil(() => intro.Finished);
            SetControls(false);
        }
        SetHidden(false);

        yield return new WaitForSeconds(darkDuration);

        StartCoroutine(Animate(clearVisionDuration, t => blurVolume.weight = 1f - Smooth(t)));
        StartCoroutine(Animate(clearVisionDuration, t => head.localRotation = Quaternion.Slerp(tilted, Quaternion.identity, Smooth(t))));

        yield return MoveEyes(0f, 0.35f, 0.8f);
        yield return MoveEyes(0.35f, 0.05f, 0.25f);
        yield return new WaitForSeconds(0.4f);
        yield return MoveEyes(0.05f, 0.6f, 0.6f);
        yield return MoveEyes(0.6f, 0.15f, 0.2f);
        yield return MoveEyes(0.15f, 1f, 1.2f);

        yield return new WaitUntil(() => blurVolume.weight <= 0f);

        head.localRotation = Quaternion.identity;
        Finish();
        SetControls(true);
        SetHidden(true);
    }

    IEnumerator MoveEyes(float from, float to, float duration)
    {
        return Animate(duration, t => SetEyes(Mathf.Lerp(from, to, Smooth(t))));
    }

    IEnumerator Animate(float duration, Action<float> step)
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            step(time / duration);
            yield return null;
        }

        step(1f);
    }

    float Smooth(float t) => t * t * (3f - 2f * t);

    void SetEyes(float open) => eyelidMaterial.SetFloat(openId, open);

    void Finish()
    {
        eyelids.gameObject.SetActive(false);
        blurVolume.weight = 0f;
    }

    void SetControls(bool awake)
    {
        foreach (Behaviour behaviour in disabledWhileWaking)
            behaviour.enabled = awake;
    }

    void SetHidden(bool awake)
    {
        foreach (GameObject hidden in hiddenWhileWaking)
            hidden.SetActive(awake);
    }
}
