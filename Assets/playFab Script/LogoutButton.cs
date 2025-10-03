using UnityEngine;
using UnityEngine.UI;

public class LogoutButton : MonoBehaviour
{
    [SerializeField] private Button logoutButton;
    [SerializeField] private bool showConfirmation = true;

    private void Start()
    {
        if (logoutButton == null)
            logoutButton = GetComponent<Button>();

        if (logoutButton != null)
            logoutButton.onClick.AddListener(OnLogoutClicked);
    }

    private void OnLogoutClicked()
    {
        if (showConfirmation)
        {
            // Simple confirmation (you can enhance this with a proper UI dialog)
            if (ConfirmLogout())
            {
                PerformLogout();
            }
        }
        else
        {
            PerformLogout();
        }
    }

    private bool ConfirmLogout()
    {
        // This is a basic confirmation. You might want to create a proper UI dialog instead.
        // For now, this will work in the Unity Editor
#if UNITY_EDITOR
        return UnityEditor.EditorUtility.DisplayDialog("Logout",
            "Are you sure you want to logout?", "Yes", "No");
#else
        // In build, just return true or implement your own dialog system
        return true;
#endif
    }

    private void PerformLogout()
    {
        Debug.Log("Logging out user...");
        loginPagePLayFab.Logout();
    }

    // Public method to logout without confirmation
    public void LogoutImmediately()
    {
        PerformLogout();
    }
}