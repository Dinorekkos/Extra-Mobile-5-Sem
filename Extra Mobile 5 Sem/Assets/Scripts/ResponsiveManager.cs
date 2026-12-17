using System;
using UnityEngine;
using UnityEngine.Events;

public enum DeviceType
{
    Mobile,
    Tablet
}

public class ResponsiveManager : MonoBehaviour
{
    [Header("Tablet Threshold (Inches)")]
    [SerializeField] private float tabletMinInches = 7.0f;
    [SerializeField] private float fallbackShortSidePixels = 768f;

    public ScreenOrientation CurrentOrientation => GetScreenOrientation();
    public DeviceType CurrentDeviceType => GetDeviceTypeByResolution(Screen.width, Screen.height);
    public bool IsPortrait() => Screen.width < Screen.height;
    public bool IsLandscape() => Screen.width >= Screen.height;
    public Vector2 CurrentScreenSize => new Vector2(Screen.width, Screen.height);
    public UnityEvent OnScreenSizeChanged { get; private set; } = new UnityEvent();

    private Vector2 _lastScreenSize;
    private ScreenOrientation _lastOrientation;

    private void Awake()
    {
        _lastScreenSize = CurrentScreenSize;
        _lastOrientation = CurrentOrientation;
    }

    private void Update()
    {
        Vector2 currentSize = CurrentScreenSize;
        ScreenOrientation currentOrient = CurrentOrientation;

        if (currentSize != _lastScreenSize || currentOrient != _lastOrientation)
        {
            _lastScreenSize = currentSize;
            _lastOrientation = currentOrient;
            OnScreenSizeChanged?.Invoke();
        }
    }

    private ScreenOrientation GetScreenOrientation()
    {
        return IsPortrait() ? ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft;
    }

    private DeviceType GetDeviceTypeByResolution(int width, int height)
    {
        float dpi = Screen.dpi;
        if (dpi > 0f)
        {
            float widthInches = width / dpi;
            float heightInches = height / dpi;
            float diagonalInches = Mathf.Sqrt(widthInches * widthInches + heightInches * heightInches);
            return diagonalInches >= tabletMinInches ? DeviceType.Tablet : DeviceType.Mobile;
        }

        float shortSide = Mathf.Min(width, height);
        return shortSide >= fallbackShortSidePixels ? DeviceType.Tablet : DeviceType.Mobile;
    }
}