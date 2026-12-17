using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    [Header("Joystick")]
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float joystickRange = 80f;

    [Header("Ability Buttons")]
    public Button ability1Button;
    public Button ability2Button;
    public Button ability3Button;
    public Button interactButton;
    public Button dodgeButton;

    [Header("Aim")]
    public RectTransform aimArea;
    public bool useTouchForAim = true;

    private Vector2 joystickCenter;
    private int joystickTouchId = -1;
    private int aimTouchId = -1;
    private Vector2 currentMoveInput;
    private Vector2 currentAimInput;

    private PlayerController player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();

        if (joystickBackground != null)
            joystickCenter = joystickBackground.position;

        if (ability1Button != null)
            ability1Button.onClick.AddListener(() => player?.GetComponent<AbilitySystem>()?.TryUseAbility(0));
        if (ability2Button != null)
            ability2Button.onClick.AddListener(() => player?.GetComponent<AbilitySystem>()?.TryUseAbility(1));
        if (ability3Button != null)
            ability3Button.onClick.AddListener(() => player?.GetComponent<AbilitySystem>()?.TryUseAbility(2));
    }

    private void Update()
    {
        HandleTouchInput();

        if (player != null)
        {
            var moveField = typeof(PlayerController).GetField("moveInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            moveField?.SetValue(player, currentMoveInput);
        }
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 0)
        {
            ResetJoystick();
            return;
        }

        foreach (Touch touch in Input.touches)
        {
            if (touch.phase == TouchPhase.Began)
            {
                if (joystickTouchId == -1 && IsInJoystickArea(touch.position))
                {
                    joystickTouchId = touch.fingerId;
                    joystickCenter = touch.position;
                    joystickBackground.position = touch.position;
                    joystickHandle.position = touch.position;
                }
                else if (aimTouchId == -1 && useTouchForAim && IsInAimArea(touch.position))
                {
                    aimTouchId = touch.fingerId;
                }
            }
            else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
            {
                if (touch.fingerId == joystickTouchId)
                {
                    UpdateJoystick(touch.position);
                }
                else if (touch.fingerId == aimTouchId)
                {
                    UpdateAim(touch.position);
                }
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                if (touch.fingerId == joystickTouchId)
                {
                    ResetJoystick();
                }
                else if (touch.fingerId == aimTouchId)
                {
                    aimTouchId = -1;
                }
            }
        }
    }

    private bool IsInJoystickArea(Vector2 pos)
    {
        if (joystickBackground == null) return pos.x < Screen.width * 0.5f;
        return pos.x < Screen.width * 0.5f;
    }

    private bool IsInAimArea(Vector2 pos)
    {
        return pos.x > Screen.width * 0.5f;
    }

    private void UpdateJoystick(Vector2 pos)
    {
        Vector2 dir = pos - joystickCenter;
        float dist = dir.magnitude;

        if (dist > joystickRange)
        {
            dir = dir.normalized * joystickRange;
        }

        joystickHandle.position = joystickCenter + dir;
        currentMoveInput = dir / joystickRange;
    }

    private void UpdateAim(Vector2 pos)
    {
        if (player == null) return;

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(pos.x, pos.y, 10f));
        currentAimInput = (worldPos - player.transform.position).normalized;

        var aimField = typeof(PlayerController).GetField("aimInput", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        aimField?.SetValue(player, currentAimInput);
    }

    private void ResetJoystick()
    {
        joystickTouchId = -1;
        currentMoveInput = Vector2.zero;
        if (joystickHandle != null && joystickBackground != null)
        {
            joystickHandle.position = joystickBackground.position;
        }
    }

    public Vector2 GetMoveInput() => currentMoveInput;
    public Vector2 GetAimInput() => currentAimInput;
}