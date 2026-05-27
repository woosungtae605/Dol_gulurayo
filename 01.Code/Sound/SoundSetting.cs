using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class SoundSetting : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;
    [SerializeField] VolumeManager volumeManager;
    private bool value;
    private void Start()
    {
        value = false;
        volumeManager.LoedSound();
        settingPanel.SetActive(value);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            value = !value;
            settingPanel.SetActive(value);
            if(value)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }
        }
    }
}
