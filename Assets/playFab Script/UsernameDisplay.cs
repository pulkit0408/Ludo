using UnityEngine;
using TMPro;

public class UsernameDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI usernameText;
    [SerializeField] private string prefix = "Welcome, ";
    [SerializeField] private bool updateContinuously = false;

    private void Start()
    {
        UpdateUsernameDisplay();
    }

    private void Update()
    {
        // Optional: Update continuously if needed
        if (updateContinuously)
        {
            UpdateUsernameDisplay();
        }
    }

    public void UpdateUsernameDisplay()
    {
        if (usernameText != null)
        {
            string displayName = string.IsNullOrEmpty(loginPagePLayFab.CurrentUsername)
                ? "Player"
                : loginPagePLayFab.CurrentUsername;

            usernameText.text = prefix + displayName;
        }
    }

    // Call this method if you want to manually refresh the display
    public void RefreshDisplay()
    {
        UpdateUsernameDisplay();
    }
}