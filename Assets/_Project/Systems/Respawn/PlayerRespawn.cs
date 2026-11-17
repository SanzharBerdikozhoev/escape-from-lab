using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Player))]
public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] Behaviour[] disabledWhileDead;

    // [Header("Fall")]
    [SerializeField] float fallDuration = 0.8f;
    [SerializeField] float fallHeight = 1.3f;
    [SerializeField] float fallRoll = 75f;

    [SerializeField] AudioClip fallSound;

    // [Header("Death screen")]
    [SerializeField] CanvasGroup deathScreen;
    [SerializeField] Image blackout;
    [SerializeField] CanvasGroup title;
    [SerializeField] CanvasGroup returnButton;
    [SerializeField] float darkenDuration = 0.6f;
    [SerializeField] float titleDuration = 1.2f;
    [SerializeField] float titleStartScale = 1.2f;
    [SerializeField] float buttonDuration = 0.4f;

    Player player;
    Prisma prisma;
    Transform cameraTransform;
    Vector3 cameraStandPosition;

    Vector3 spawnPosition;
    Quaternion spawnRotation;
    int reachedOrder = int.MinValue;

    public bool IsDead { get; private set; }

    void Awake()
    {
        player = GetComponent<Player>();
        prisma = GetComponentInChildren<Prisma>();
        cameraTransform = player.cameraTransform;
        cameraStandPosition = cameraTransform.localPosition;

        spawnPosition = transform.position;
        spawnRotation = transform.rotation;

        HideDeathScreen();
    }

    public void SetCheckpoint(int order, Transform spawnPoint)
    {
        if (order <= reachedOrder)
            return;

        reachedOrder = order;
        spawnPosition = spawnPoint.position;
        spawnRotation = Quaternion.Euler(0f, spawnPoint.eulerAngles.y, 0f);

        RespawnReset.SaveAll();
    }

    public void Die()
    {
        if (IsDead)
            return;

        IsDead = true;

        if (prisma != null && prisma.Held != null)
            prisma.ForceRelease(prisma.Held);

        SetControlsEnabled(false);
        SetCursorFree(true);
        StartCoroutine(DeathSequence());
    }

    public void ReturnToCheckpoint()
    {
        StopAllCoroutines();
        HideDeathScreen();

        RespawnReset.RestoreAll();

        cameraTransform.localPosition = cameraStandPosition;
        player.Teleport(spawnPosition, spawnRotation);

        SetCursorFree(false);
        SetControlsEnabled(true);
        IsDead = false;
    }

    IEnumerator DeathSequence()
    {
        Quaternion standRotation = cameraTransform.localRotation;
        Quaternion lyingRotation = standRotation * Quaternion.Euler(0f, 0f, fallRoll);
        Vector3 lyingPosition = cameraStandPosition + Vector3.down * fallHeight;
        float darknessAfterFall = fallDuration / (fallDuration + darkenDuration);

        deathScreen.alpha = 1f;

        yield return Animate(fallDuration, t =>
        {
            float fall = t * t;
            cameraTransform.localRotation = Quaternion.Slerp(standRotation, lyingRotation, fall);
            cameraTransform.localPosition = Vector3.Lerp(cameraStandPosition, lyingPosition, fall);
            SetBlackout(darknessAfterFall * t);
        });

        if (fallSound != null)
            AudioSource.PlayClipAtPoint(fallSound, cameraTransform.position);

        yield return Animate(darkenDuration, t => SetBlackout(Mathf.Lerp(darknessAfterFall, 1f, t)));

        yield return Animate(titleDuration, t =>
        {
            float easeOut = 1f - (1f - t) * (1f - t);
            title.alpha = t;
            title.transform.localScale = Vector3.one * Mathf.Lerp(titleStartScale, 1f, easeOut);
        });

        deathScreen.interactable = true;
        deathScreen.blocksRaycasts = true;

        yield return Animate(buttonDuration, t => returnButton.alpha = t);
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

    void HideDeathScreen()
    {
        if (deathScreen == null)
            return;

        deathScreen.alpha = 0f;
        deathScreen.interactable = false;
        deathScreen.blocksRaycasts = false;
        SetBlackout(0f);
        title.alpha = 0f;
        returnButton.alpha = 0f;
    }

    void SetBlackout(float alpha)
    {
        Color color = blackout.color;
        color.a = alpha;
        blackout.color = color;
    }

    void SetControlsEnabled(bool enabled)
    {
        foreach (Behaviour behaviour in disabledWhileDead)
            behaviour.enabled = enabled;
    }

    void SetCursorFree(bool free)
    {
        Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = free;
    }
}
