using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPanelController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject panel;         // Assign your panel GameObject here (which contains two buttons)
    public Button menuButton;        // Assign your Menu button here (always visible)
    public Button startSceneButton;  // Assign the first button inside panel (loads start scene)
    public Button closePanelButton;
    

    void Start()
    {
        // Ensure panel is initially disabled
        panel.SetActive(false);

        // Add listeners to buttons
        menuButton.onClick.AddListener(OpenPanel);
        startSceneButton.onClick.AddListener(LoadStartScene);
        closePanelButton.onClick.AddListener(ClosePanel);
    }

    void OpenPanel()
    {
        panel.SetActive(true);
        
    }

    void ClosePanel()
    {
        panel.SetActive(false);
        
    }

    void LoadStartScene()
    {
        // Replace "StartScene" with the actual name of your start scene
        SceneManager.LoadScene("start");
    }
}
