using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;

    void Start()
    {
        volumeSlider.value = PlayerPrefs.GetFloat("SavedVolume", 1f);
        volumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetVolume);
    }
}
