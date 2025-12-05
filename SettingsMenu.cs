using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections.Generic;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle vSyncToggle;
    public Toggle fullscreenToggle;

    public Slider brightnessSlider;
    public Slider contrastSlider;
    public Slider colorSlider;

    [Header("Post Processing")]
    public Volume postProcessVolume;
    private ColorAdjustments colorAdjustments;

    private List<Resolution> uniqueResolutions;

    void Start()
    {
        if (postProcessVolume != null && postProcessVolume.profile.TryGet(out colorAdjustments))
        {
            Debug.Log("ColorAdjustments found successfully");
        }
        else
        {
            Debug.LogWarning("ColorAdjustments not found on Volume.");
        }

        PopulateResolutions();
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        vSyncToggle.isOn = QualitySettings.vSyncCount > 0;
        vSyncToggle.onValueChanged.AddListener(SetVSync);

        fullscreenToggle.isOn = Screen.fullScreenMode != FullScreenMode.Windowed;
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);

        brightnessSlider.SetValueWithoutNotify(0f);
        contrastSlider.SetValueWithoutNotify(0f);
        colorSlider.SetValueWithoutNotify(1f);

        if (colorAdjustments != null)
        {
            colorAdjustments.postExposure.overrideState = true;
            colorAdjustments.contrast.overrideState = true;
            colorAdjustments.colorFilter.overrideState = true;
            
            colorAdjustments.postExposure.value = 0f;
            colorAdjustments.contrast.value = 0f;
            colorAdjustments.colorFilter.value = Color.white;
        }

        brightnessSlider.onValueChanged.AddListener(SetBrightness);
        contrastSlider.onValueChanged.AddListener(SetContrast);
        colorSlider.onValueChanged.AddListener(SetColorTint);

        Debug.Log("Settings Menu initialized successfully");
    }

    void PopulateResolutions()
    {
        Resolution[] allRes = Screen.resolutions;
        uniqueResolutions = new List<Resolution>();
        List<string> options = new List<string>();

        int currentIndex = 0;

        foreach (Resolution res in allRes)
        {
            string option = res.width + " x " + res.height;

            if (!options.Contains(option))
            {
                options.Add(option);
                uniqueResolutions.Add(res);
            }

            if (res.width == Screen.currentResolution.width &&
                res.height == Screen.currentResolution.height)
            {
                currentIndex = uniqueResolutions.Count - 1;
            }
        }

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();

        Debug.Log($"Resolutions populated. Current: {uniqueResolutions[currentIndex].width}x{uniqueResolutions[currentIndex].height}");
    }

    public void SetResolution(int index)
    {
        Debug.Log($"SetResolution called with index: {index}");
        
        if (index < 0 || index >= uniqueResolutions.Count)
        {
            Debug.LogWarning($"Invalid resolution index: {index}");
            return;
        }

        Resolution res = uniqueResolutions[index];
        Debug.Log($"Attempting to set resolution to: {res.width}x{res.height}");
        
        Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);
        
        Debug.Log($"Screen resolution after change: {Screen.width}x{Screen.height}");
    }

    public void SetVSync(bool enabled)
    {
        Debug.Log($"SetVSync called: {enabled}");
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        Debug.Log($"VSync count is now: {QualitySettings.vSyncCount}");
    }
    public void SetFullscreen(bool enabled)
    {
        Debug.Log($"SetFullscreen called: {enabled}");
        
        if (enabled)
        {
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
        else
        {
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
        
        Debug.Log($"Fullscreen mode is now: {Screen.fullScreenMode}");
    }

    public void SetBrightness(float value)
    {
        Debug.Log($"SetBrightness called: {value}");
        ApplyVisualSettings();
    }

    public void SetContrast(float value)
    {
        Debug.Log($"SetContrast called: {value}");
        ApplyVisualSettings();
    }

    public void SetColorTint(float value)
    {
        Debug.Log($"SetColorTint called: {value}");
        ApplyVisualSettings();
    }

    void ApplyVisualSettings()
    {
        if (colorAdjustments == null)
        {
            Debug.LogWarning("ColorAdjustments is null, cannot apply visual settings");
            return;
        }

        float brightness = brightnessSlider.value;
        float contrast = contrastSlider.value;
        float colorTint = colorSlider.value;

        colorAdjustments.postExposure.value = brightness;
        colorAdjustments.contrast.value = contrast * 40f;
        colorAdjustments.colorFilter.value = new Color(colorTint, colorTint, colorTint);

        Debug.Log($"Visual settings applied - Brightness: {brightness}, Contrast: {contrast}, Color: {colorTint}");
    }

    void OnDestroy()
    {
        if (resolutionDropdown != null)
            resolutionDropdown.onValueChanged.RemoveListener(SetResolution);
        
        if (vSyncToggle != null)
            vSyncToggle.onValueChanged.RemoveListener(SetVSync);
        
        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
        
        if (brightnessSlider != null)
            brightnessSlider.onValueChanged.RemoveListener(SetBrightness);
        
        if (contrastSlider != null)
            contrastSlider.onValueChanged.RemoveListener(SetContrast);
        
        if (colorSlider != null)
            colorSlider.onValueChanged.RemoveListener(SetColorTint);
    }
}