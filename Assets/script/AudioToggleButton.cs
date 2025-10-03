using UnityEngine;
using UnityEngine.UI;

public class AudioToggleButton : MonoBehaviour
{
    [Header("Visual Indicators (Optional)")]
    public GameObject audioOnIcon;   // GameObject to show when audio is ON
    public GameObject audioOffIcon;  // GameObject to show when audio is OFF
    public Text buttonText;          // Text component to change button text

    [Header("Button Text (Optional)")]
    public string audioOnText = "🔊";   // Text when audio is ON
    public string audioOffText = "🔇";  // Text when audio is OFF

    private Button audioButton;
    private bool isAudioOn = true;  // Track current audio state

    private void Start()
    {
        // Get button component
        audioButton = GetComponent<Button>();

        // Add click listener
        if (audioButton != null)
            audioButton.onClick.AddListener(ToggleAudio);

        // Initialize visual state
        UpdateVisuals();
    }

    public void ToggleAudio()
    {
        if (AudioManager.Instance != null)
        {
            if (isAudioOn)
            {
                // Mute all audio
                AudioManager.Instance.MuteAllAudio();
                isAudioOn = false;
                Debug.Log("Audio: MUTED");
            }
            else
            {
                // Unmute all audio
                AudioManager.Instance.UnmuteAllAudio();
                isAudioOn = true;
                Debug.Log("Audio: UNMUTED");
            }

            UpdateVisuals();
        }
        else
        {
            Debug.LogWarning("AudioManager instance not found!");
        }
    }

    private void UpdateVisuals()
    {
        // Update icon visibility
        if (audioOnIcon != null)
            audioOnIcon.SetActive(isAudioOn);

        if (audioOffIcon != null)
            audioOffIcon.SetActive(!isAudioOn);

        // Update button text
        if (buttonText != null)
        {
            buttonText.text = isAudioOn ? audioOnText : audioOffText;
        }
    }

    // Public method to check current audio state
    public bool IsAudioOn()
    {
        return isAudioOn;
    }

    // Public method to set audio state without clicking (if needed)
    public void SetAudioState(bool audioOn)
    {
        if (audioOn != isAudioOn)
        {
            ToggleAudio();
        }
    }
}