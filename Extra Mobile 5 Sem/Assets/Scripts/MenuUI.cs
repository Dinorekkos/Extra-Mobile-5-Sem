using UnityEngine;
using UnityEngine.UI;

public class MenuUI : UIWindow
{
    [Header("Menu Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;

    [Header("Responsive Elements")]
    [SerializeField] private ResponsiveElement playResponsive;
    [SerializeField] private ResponsiveElement settingsResponsive;
    [SerializeField] private ResponsiveElement creditsResponsive;

    private void Awake()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        creditsButton.onClick.AddListener(OnCreditsClicked);

        CacheResponsiveElements();
    }

    private void OnEnable()
    {
        RefreshResponsiveElements();
    }

    public void RefreshResponsiveElements()
    {
        CacheResponsiveElements();

        if (playResponsive != null) playResponsive.UpdateAnchors();
        if (settingsResponsive != null) settingsResponsive.UpdateAnchors();
        if (creditsResponsive != null) creditsResponsive.UpdateAnchors();
    }

    private void CacheResponsiveElements()
    {
        if (playResponsive == null && playButton != null)
            playResponsive = playButton.GetComponent<ResponsiveElement>();

        if (settingsResponsive == null && settingsButton != null)
            settingsResponsive = settingsButton.GetComponent<ResponsiveElement>();

        if (creditsResponsive == null && creditsButton != null)
            creditsResponsive = creditsButton.GetComponent<ResponsiveElement>();
    }

    private void OnPlayClicked()
    {
        Debug.Log("play");
    }

    private void OnSettingsClicked()
    {
        Debug.Log("settings");
    }

    private void OnCreditsClicked()
    {
        Debug.Log("credits");
    }
}