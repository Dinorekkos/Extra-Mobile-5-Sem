using NaughtyAttributes;
using UnityEngine;

public class ResponsiveElement : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private RectTransform rectTransform;

    [Header("Mobile Anchors")]
    [SerializeField] private Vector2 mobileAnchorMin = new Vector2(0, 0);
    [SerializeField] private Vector2 mobileAnchorMax = new Vector2(0, 0);

    [Header("Tablet Anchors")]
    [SerializeField] private Vector2 tabletAnchorMin = new Vector2(0, 0);
    [SerializeField] private Vector2 tabletAnchorMax = new Vector2(0, 0);

    [SerializeField] private ResponsiveManager _responsiveManager;

    private void Awake()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (_responsiveManager == null)
        {
            _responsiveManager = FindAnyObjectByType<ResponsiveManager>();
        }
    }

    private void OnEnable()
    {
        if (_responsiveManager != null)
        {
            _responsiveManager.OnScreenSizeChanged.AddListener(UpdateAnchors);
        }
    }

    private void OnDisable()
    {
        if (_responsiveManager != null)
        {
            _responsiveManager.OnScreenSizeChanged.RemoveListener(UpdateAnchors);
        }
    }

    private void Start()
    {
        if (_responsiveManager == null)
        {
            _responsiveManager = FindAnyObjectByType<ResponsiveManager>();
            if (_responsiveManager != null)
            {
                _responsiveManager.OnScreenSizeChanged.AddListener(UpdateAnchors);
            }
        }

        UpdateAnchors();
    }

    public void UpdateAnchors()
    {
        if (rectTransform == null || _responsiveManager == null)
        {
            return;
        }

        if (_responsiveManager.CurrentDeviceType == DeviceType.Tablet)
        {
            SetTabletAnchors();
        }
        else
        {
            SetMobileAnchors();
        }
    }

    private void SetTabletAnchors()
    {
        rectTransform.anchorMin = tabletAnchorMin;
        rectTransform.anchorMax = tabletAnchorMax;
    }

    private void SetMobileAnchors()
    {
        rectTransform.anchorMin = mobileAnchorMin;
        rectTransform.anchorMax = mobileAnchorMax;
    }

    [Button("Save Mobile Anchors")]
    private void SaveMobileAnchors()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform != null)
        {
            mobileAnchorMin = rectTransform.anchorMin;
            mobileAnchorMax = rectTransform.anchorMax;
        }
    }

    [Button("Save Tablet Anchors")]
    private void SaveTabletAnchors()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform != null)
        {
            tabletAnchorMin = rectTransform.anchorMin;
            tabletAnchorMax = rectTransform.anchorMax;
        }
    }
}