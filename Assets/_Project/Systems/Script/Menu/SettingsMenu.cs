using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;
    public Slider sensitivitySlider;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);

    
        volumeSlider.value = volume;
        sensitivitySlider.value = sensitivity;

        AudioListener.volume = volume;

        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }
}