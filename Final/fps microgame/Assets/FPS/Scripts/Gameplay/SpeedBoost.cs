using System.Collections;
using Unity.FPS.Game;
using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SpeedBoost : MonoBehaviour
{
    public float SpeedMultiplier = 2f;
    public float BoostDuration = 3f;

    public float FovIncrease = 15f;
    public float FovTransitionSpeed = 10f;

    public Key TriggerKey = Key.F;
    public float RechargeDuration = 10f;
    public float KillCooldownReduction = 2f;

    public Slider PowerupMeterSlider;
    public Color ChargingColor = new Color(0.2f, 0.6f, 1f, 1f);
    public Color ReadyColor = new Color(0.2f, 1f, 0.3f, 1f);

    private float currentChargeTime = 0f;
    private bool isBoostActive = false;
    private PlayerCharacterController playerController;
    private Camera playerCamera;
    private float defaultFov;
    private float targetFov;
    private Image fillImage;

    void Start()
    {
        playerController = GetComponent<PlayerCharacterController>();

        if (playerController != null && playerController.PlayerCamera != null)
        {
            playerCamera = playerController.PlayerCamera;
            defaultFov = playerCamera.fieldOfView;
            targetFov = defaultFov;
        }

        // Grab the Image component from the Slider's Fill Rect
        if (PowerupMeterSlider != null && PowerupMeterSlider.fillRect != null)
        {
            fillImage = PowerupMeterSlider.fillRect.GetComponent<Image>();
        }

        // Start fully charged and ready to use
        currentChargeTime = RechargeDuration;

        if (PowerupMeterSlider != null)
        {
            PowerupMeterSlider.minValue = 0f;
            PowerupMeterSlider.maxValue = RechargeDuration;
        }

        UpdateMeterUI();

        EventManager.AddListener<EnemyKillEvent>(OnEnemyKilled);
    }

    void OnDestroy()
    {
        EventManager.RemoveListener<EnemyKillEvent>(OnEnemyKilled);
    }

    void Update()
    {
        if (playerCamera != null)
        {
            playerCamera.fieldOfView = Mathf.Lerp(
                playerCamera.fieldOfView,
                targetFov,
                Time.deltaTime * FovTransitionSpeed
            );
        }

        if (!isBoostActive && currentChargeTime < RechargeDuration)
        {
            AddChargeTime(Time.deltaTime);
        }

        if (!isBoostActive && currentChargeTime >= RechargeDuration && Keyboard.current != null && Keyboard.current[TriggerKey].wasPressedThisFrame)
        {
            StartCoroutine(ActivateSpeedBoost());
        }
    }

    void OnEnemyKilled(EnemyKillEvent evt)
    {
        if (!isBoostActive && currentChargeTime < RechargeDuration)
        {
            AddChargeTime(KillCooldownReduction);
        }
    }

    void AddChargeTime(float seconds)
    {
        currentChargeTime = Mathf.Clamp(currentChargeTime + seconds, 0f, RechargeDuration);
        UpdateMeterUI();
    }

    void UpdateMeterUI()
    {
        if (PowerupMeterSlider != null)
        {
            PowerupMeterSlider.value = currentChargeTime;
        }

        if (fillImage != null)
        {
            bool isReady = !isBoostActive && currentChargeTime >= RechargeDuration;
            fillImage.color = isReady ? ReadyColor : ChargingColor;
        }
    }

    IEnumerator ActivateSpeedBoost()
    {
        if (playerController == null)
            yield break;

        isBoostActive = true;
        targetFov = defaultFov + FovIncrease;

        // Empty the meter and reset color to ChargingColor
        currentChargeTime = 0f;
        UpdateMeterUI();

        float originalGroundSpeed = playerController.MaxSpeedOnGround;
        float originalAirSpeed = playerController.MaxSpeedInAir;

        playerController.MaxSpeedOnGround *= SpeedMultiplier;
        playerController.MaxSpeedInAir *= SpeedMultiplier;

        yield return new WaitForSeconds(BoostDuration);

        playerController.MaxSpeedOnGround = originalGroundSpeed;
        playerController.MaxSpeedInAir = originalAirSpeed;
        targetFov = defaultFov;

        isBoostActive = false;
    }
}
