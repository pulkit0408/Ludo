using UnityEngine;
using UnityEngine.SceneManagement;

// Add this script to any GameObject and call PlayButtonClickSound() from button's OnClick event
public class ButtonSoundPlayer : MonoBehaviour
{
    public GameObject settingPanel;

    // Call this method from button's OnClick event in the inspector
    public void PlayButtonClickSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
    public void setting()
    {
        settingPanel.SetActive(true);
    }
    public void back()
    {
        settingPanel.SetActive(false);
    }public void home()
    {
        SceneManager.LoadScene("start");
    }
}