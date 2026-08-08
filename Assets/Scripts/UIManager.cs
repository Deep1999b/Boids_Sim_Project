using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Container Panel & Toggle")]
    [SerializeField] private RectTransform uiPanelRect;
    [SerializeField] private Button toggleButton;

    [Header("Animation Settings")]
    [SerializeField] private Vector2 visiblePosition = new Vector2(24, -24);
    [SerializeField] private Vector2 hiddenPosition = new Vector2(-400, -24);
    [SerializeField] private float animSpeed = 12f;

    [Header("Spawning Control")]
    [SerializeField] private TMP_InputField spawnCountInput;
    [SerializeField] private Button restartButton;

    [Header("Flocking Weight Sliders")]
    [SerializeField] private Slider targetWeightSlider;
    [SerializeField] private Slider separationWeightSlider;
    [SerializeField] private Slider alignmentWeightSlider;
    [SerializeField] private Slider cohesionWeightSlider;
    [SerializeField] private Slider wanderWeightSlider;

    [Header("Flocking Setting Sliders")]
    [SerializeField] private Slider neighborRadiusSlider;
    [SerializeField] private Slider avoidanceRadiusSlider;
    [SerializeField] private Slider fieldOfViewSlider;

    [Header("Value Labels")]
    [SerializeField] private TMP_Text targetWeightText;
    [SerializeField] private TMP_Text separationWeightText;
    [SerializeField] private TMP_Text alignmentWeightText;
    [SerializeField] private TMP_Text cohesionWeightText;
    [SerializeField] private TMP_Text wanderWeightText;
    [SerializeField] private TMP_Text neighborRadiusText;
    [SerializeField] private TMP_Text avoidanceRadiusText;
    [SerializeField] private TMP_Text fieldOfViewText;

    private bool isOpen = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (uiPanelRect != null)
        {
            uiPanelRect.anchoredPosition = hiddenPosition;
        }

        UpdateToggleButtonState();
        InitializeControls();
        BindControlEvents();
    }

    private void Update()
    {
        // Smoothly animate panel position in/out of screen
        if (uiPanelRect != null)
        {
            Vector2 targetPos = isOpen ? visiblePosition : hiddenPosition;
            uiPanelRect.anchoredPosition = Vector2.Lerp(uiPanelRect.anchoredPosition, targetPos, Time.deltaTime * animSpeed);
        }

        // Outside click detection to close panel when active
        if (isOpen && Input.GetMouseButtonDown(0))
        {
            CheckOutsideClick();
        }
    }

    public void ToggleUI()
    {
        isOpen = !isOpen;
        UpdateToggleButtonState();
    }

    public void OpenUI()
    {
        isOpen = true;
        UpdateToggleButtonState();
    }

    public void CloseUI()
    {
        isOpen = false;
        UpdateToggleButtonState();
    }

    private void UpdateToggleButtonState()
    {
        if (toggleButton != null)
        {
            toggleButton.gameObject.SetActive(!isOpen);
        }
    }

    private void CheckOutsideClick()
    {
        if (uiPanelRect == null) return;

        Vector2 mousePos = Input.mousePosition;

        // If toggle button is active and clicked, let toggle handler manage it
        if (toggleButton != null && toggleButton.gameObject.activeSelf)
        {
            RectTransform toggleRect = toggleButton.GetComponent<RectTransform>();
            if (toggleRect != null && RectTransformUtility.RectangleContainsScreenPoint(toggleRect, mousePos))
            {
                return;
            }
        }

        // If clicking inside the UI panel, stay open
        if (RectTransformUtility.RectangleContainsScreenPoint(uiPanelRect, mousePos))
        {
            return;
        }

        // Otherwise clicked outside UI panel, close it!
        CloseUI();
    }

    private void InitializeControls()
    {
        if (BoidsManager.Instance == null) return;

        var bm = BoidsManager.Instance;

        if (spawnCountInput != null) { spawnCountInput.text = bm.spawnCount.ToString(); }

        if (targetWeightSlider) { targetWeightSlider.value = bm.targetWeight; UpdateLabel(targetWeightText, bm.targetWeight); }
        if (separationWeightSlider) { separationWeightSlider.value = bm.separationWeight; UpdateLabel(separationWeightText, bm.separationWeight); }
        if (alignmentWeightSlider) { alignmentWeightSlider.value = bm.alignmentWeight; UpdateLabel(alignmentWeightText, bm.alignmentWeight); }
        if (cohesionWeightSlider) { cohesionWeightSlider.value = bm.cohesionWeight; UpdateLabel(cohesionWeightText, bm.cohesionWeight); }
        if (wanderWeightSlider) { wanderWeightSlider.value = bm.wanderWeight; UpdateLabel(wanderWeightText, bm.wanderWeight); }

        if (neighborRadiusSlider) { neighborRadiusSlider.value = bm.neighborRadius; UpdateLabel(neighborRadiusText, bm.neighborRadius); }
        if (avoidanceRadiusSlider) { avoidanceRadiusSlider.value = bm.avoidanceRadius; UpdateLabel(avoidanceRadiusText, bm.avoidanceRadius); }
        if (fieldOfViewSlider) { fieldOfViewSlider.value = bm.fieldOfView; UpdateLabel(fieldOfViewText, bm.fieldOfView); }
    }

    private void BindControlEvents()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleUI);
        }

        if (spawnCountInput != null)
        {
            spawnCountInput.onEndEdit.AddListener(textVal => {
                if (int.TryParse(textVal, out int count))
                {
                    if (BoidsManager.Instance != null) BoidsManager.Instance.spawnCount = count;
                }
            });
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(() => {
                if (BoidsManager.Instance != null)
                {
                    if (spawnCountInput != null && int.TryParse(spawnCountInput.text, out int count))
                    {
                        BoidsManager.Instance.spawnCount = count;
                    }
                    BoidsManager.Instance.RestartSimulation();
                }
            });
        }

        if (targetWeightSlider)
        {
            targetWeightSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.targetWeight = val;
                UpdateLabel(targetWeightText, val);
            });
        }

        if (separationWeightSlider)
        {
            separationWeightSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.separationWeight = val;
                UpdateLabel(separationWeightText, val);
            });
        }

        if (alignmentWeightSlider)
        {
            alignmentWeightSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.alignmentWeight = val;
                UpdateLabel(alignmentWeightText, val);
            });
        }

        if (cohesionWeightSlider)
        {
            cohesionWeightSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.cohesionWeight = val;
                UpdateLabel(cohesionWeightText, val);
            });
        }

        if (wanderWeightSlider)
        {
            wanderWeightSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.wanderWeight = val;
                UpdateLabel(wanderWeightText, val);
            });
        }

        if (neighborRadiusSlider)
        {
            neighborRadiusSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.neighborRadius = val;
                UpdateLabel(neighborRadiusText, val);
            });
        }

        if (avoidanceRadiusSlider)
        {
            avoidanceRadiusSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.avoidanceRadius = val;
                UpdateLabel(avoidanceRadiusText, val);
            });
        }

        if (fieldOfViewSlider)
        {
            fieldOfViewSlider.onValueChanged.AddListener(val => {
                if (BoidsManager.Instance != null) BoidsManager.Instance.fieldOfView = val;
                UpdateLabel(fieldOfViewText, val);
            });
        }
    }

    private void UpdateLabel(TMP_Text labelText, float value)
    {
        if (labelText != null)
        {
            labelText.text = value.ToString("F2");
        }
    }
}
