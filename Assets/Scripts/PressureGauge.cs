using UnityEngine;

using UnityEngine.EventSystems;

using UnityEngine.Events;

using UnityEngine.UI;
using System.Collections;

public class PressureGauge : MonoBehaviour,

    IPointerClickHandler,

    IPointerDownHandler,

    IPointerUpHandler

{

    [Header("PUMP IMAGE")]

    [SerializeField] private Image pumpImage;

    [SerializeField] private Sprite notPressedSprite;

    [SerializeField] private Sprite pressedSprite;

    [Header("PUMP SOUND")]
    [Tooltip("Sound played each time the player taps the pump.")]
    [SerializeField] private AudioClip pumpSound;

    [Range(0f, 1f)]
    [SerializeField] private float pumpSoundVolume = 1f;

    [Header("GAUGE")]

    [SerializeField] private RectTransform needle;

    [Header("NEEDLE TICK SOUND")]
    [Tooltip("Short tick sound played each time the gauge needle moves.")]
    [SerializeField] private AudioClip needleTickSound;

    [Range(0f, 1f)]
    [SerializeField] private float needleTickVolume = 1f;

    [SerializeField] private float needleAngleAtZero = 0f;

    [SerializeField] private float[] clickAngles =

    {

        45f,

        90f,

        135f

    };

    [SerializeField] private float dialMaxValue = 120f;

    [SerializeField] private float needleMoveDuration = 0.2f;

    [Header("TARGET PRESSURE")]

    [SerializeField] private float targetPressure = 120f;

    [SerializeField] private int clicksToReachTarget = 3;

    [Header("SCENE TRANSITION")]

    [Tooltip("The current GameObject/scene to disable when the target pressure is reached.")]

    [SerializeField] private GameObject objectToDisable;

    [Tooltip("The next GameObject/scene to enable when the target pressure is reached.")]

    [SerializeField] private GameObject objectToEnable;

    [Header("EVENTS")]

    public UnityEvent onTargetReached;

    public UnityEvent onPump;

    // State

    private bool canInteract;

    private int clickCount;

    private float currentPressure;

    private bool targetReached;

    private Coroutine needleCoroutine;

    private bool needleMoving;

    private void Awake()

    {

        // Find pump image automatically if not assigned

        if (pumpImage == null)

        {

            pumpImage = GetComponent<Image>();

        }

        // Store original pump sprite

        if (pumpImage != null && notPressedSprite == null)

        {

            notPressedSprite = pumpImage.sprite;

        }

        // Reset gauge

        if (needle != null)

        {

            needle.localRotation =

                Quaternion.Euler(0f, 0f, needleAngleAtZero);

        }

    }

    private void Start()
    {
        canInteract = true;
    }

    // --------------------------------------------------

    // PUMP PRESS

    // --------------------------------------------------

    public void OnPointerDown(PointerEventData eventData)

    {

        if (!canInteract || targetReached || needleMoving)

            return;

        if (pumpImage != null && pressedSprite != null)

        {

            pumpImage.sprite = pressedSprite;

        }

    }

    public void OnPointerUp(PointerEventData eventData)

    {

        if (targetReached)

            return;

        if (pumpImage != null && notPressedSprite != null)

        {

            pumpImage.sprite = notPressedSprite;

        }

    }

    public void OnPointerClick(PointerEventData eventData)

    {

        if (!canInteract || targetReached || needleMoving)

            return;

        clickCount++;

        // Play the pump sound through AudioManager so it follows the game's SFX volume.
        if (pumpSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(pumpSound, pumpSoundVolume);
        }

        // Calculate pressure

        currentPressure =

            (targetPressure / clicksToReachTarget) * clickCount;

        currentPressure =

            Mathf.Clamp(currentPressure, 0f, dialMaxValue);

        // Check target before starting the needle animation so the final
        // animation is the one that controls the scene/object transition.
        if (clickCount >= clicksToReachTarget)
        {
            currentPressure = targetPressure;
            targetReached = true;
        }

        UpdateNeedle();

        // Trigger pump event

        onPump?.Invoke();

    }

    // --------------------------------------------------

    // NEEDLE

    // --------------------------------------------------

    private void UpdateNeedle()

    {

        if (needle == null)
        {
            FinishNeedleMovement();
            return;
        }

        float targetAngle;

        if (clickCount <= 0)

        {

            targetAngle = needleAngleAtZero;

        }

        else

        {

            int angleIndex =

                Mathf.Clamp(clickCount - 1, 0, clickAngles.Length - 1);

            targetAngle = clickAngles[angleIndex];

        }

        if (needleCoroutine != null)
        {
            StopCoroutine(needleCoroutine);
        }

        needleMoving = true;

        needleCoroutine =

            StartCoroutine(

                AnimateNeedle(targetAngle)

            );

    }

    private IEnumerator AnimateNeedle(float targetAngle)

    {

        float startAngle =

            needle.localEulerAngles.z;

        // Play one short tick through AudioManager when the needle starts moving.
        if (needleTickSound != null &&
            Mathf.Abs(Mathf.DeltaAngle(startAngle, targetAngle)) > 0.01f)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(
                    needleTickSound,
                    needleTickVolume
                );
            }
        }

        // Convert 0-360 to -180 to 180

        if (startAngle > 180f)

            startAngle -= 360f;

        float elapsed = 0f;

        while (elapsed < needleMoveDuration)

        {

            elapsed += Time.deltaTime;

            float t =

                Mathf.Clamp01(

                    elapsed / needleMoveDuration

                );

            // Smooth movement

            t = Mathf.SmoothStep(0f, 1f, t);

            float currentAngle =

                Mathf.Lerp(

                    startAngle,

                    targetAngle,

                    t

                );

            needle.localRotation =

                Quaternion.Euler(

                    0f,

                    0f,

                    currentAngle

                );

            yield return null;

        }

        needle.localRotation =

            Quaternion.Euler(

                0f,

                0f,

                targetAngle

            );

        needleCoroutine = null;
        needleMoving = false;

        FinishNeedleMovement();

    }

    private void FinishNeedleMovement()
    {
        needleMoving = false;

        // Do not change scene/object until the final needle animation is complete.
        if (targetReached)
        {
            if (objectToDisable != null)
            {
                objectToDisable.SetActive(false);
            }

            if (objectToEnable != null)
            {
                objectToEnable.SetActive(true);
            }

            onTargetReached?.Invoke();
            canInteract = false;
            return;
        }

        // Allow the next pump only after the needle has finished moving.
        canInteract = true;
    }

    // --------------------------------------------------

    // RESET

    // --------------------------------------------------

    public void ResetGauge()

    {

        clickCount = 0;

        currentPressure = 0f;

        targetReached = false;

        canInteract = false;

        if (pumpImage != null &&

            notPressedSprite != null)

        {

            pumpImage.sprite = notPressedSprite;

        }

        if (needleCoroutine != null)

        {

            StopCoroutine(needleCoroutine);

            needleCoroutine = null;

        }

        if (needle != null)

        {

            needle.localRotation =

                Quaternion.Euler(

                    0f,

                    0f,

                    needleAngleAtZero

                );

        }

        canInteract = true;

    }

}
