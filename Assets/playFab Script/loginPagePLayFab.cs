using UnityEngine;
using TMPro;
using PlayFab;
using PlayFab.ClientModels;
using System;
using UnityEngine.SceneManagement;
using System.Collections;

public class loginPagePLayFab : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TopText;
    [SerializeField] TextMeshProUGUI MessageText;

    [Header("Login")]
    [SerializeField] TMP_InputField EmailLoginInput;
    [SerializeField] TMP_InputField PasswordLoginput;
    [SerializeField] GameObject LoginPage;

    [Header("Register")]
    [SerializeField] TMP_InputField UsernameRegisterInput;
    [SerializeField] TMP_InputField EmailRegisterInput;
    [SerializeField] TMP_InputField PasswordRegisterinput;
    [SerializeField] GameObject RegisterPage;

    [Header("Recovery")]
    [SerializeField] TMP_InputField EmailRecoveryInput;
    [SerializeField] GameObject RecoveryrPage;

    // Static property to access username from any scene
    public static string CurrentUsername { get; private set; } = "";

    private const string USERNAME_KEY = "SavedUsername";
    private const string LOGIN_STATUS_KEY = "IsLoggedIn";

    private void Start()
    {
        // Check if user was previously logged in
        if (PlayerPrefs.GetInt(LOGIN_STATUS_KEY, 0) == 1)
        {
            // User was logged in, get saved username and proceed to next scene
            CurrentUsername = PlayerPrefs.GetString(USERNAME_KEY, "Player");
            LoadNextScene();
        }
        else
        {
            // Show login page
            openloginpage();
        }
    }

    #region Button Functions

    public void RegisterUser()
    {
        if (string.IsNullOrEmpty(UsernameRegisterInput.text) ||
            string.IsNullOrEmpty(EmailRegisterInput.text) ||
            string.IsNullOrEmpty(PasswordRegisterinput.text))
        {
            MessageText.text = "Please fill in all fields";
            return;
        }

        var request = new RegisterPlayFabUserRequest
        {
            DisplayName = UsernameRegisterInput.text,
            Email = EmailRegisterInput.text,
            Password = PasswordRegisterinput.text,
            RequireBothUsernameAndEmail = false
        };
        MessageText.text = "Creating account...";
        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnError);
    }

    public void Login()
    {
        if (string.IsNullOrEmpty(EmailLoginInput.text) ||
            string.IsNullOrEmpty(PasswordLoginput.text))
        {
            MessageText.text = "Please enter email and password";
            return;
        }

        var request = new LoginWithEmailAddressRequest
        {
            Email = EmailLoginInput.text,
            Password = PasswordLoginput.text,
        };
        MessageText.text = "Logging in...";
        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnError);
    }

    public void LoginAsGuest()
    {
        MessageText.text = "Logging in as guest...";

        var request = new LoginWithCustomIDRequest
        {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnGuestLoginSuccess, OnError);
    }

    public void RecoverUser()
    {
        if (string.IsNullOrEmpty(EmailRecoveryInput.text))
        {
            MessageText.text = "Please enter your email";
            return;
        }

        var request = new SendAccountRecoveryEmailRequest
        {
            Email = EmailRecoveryInput.text,
            TitleId = PlayFabSettings.TitleId,
        };
        PlayFabClientAPI.SendAccountRecoveryEmail(request, OnRecoverySuccess, OnErrorRecovery);
    }

    // Static method to logout (can be called from any scene)
    public static void Logout()
    {
        // Clear saved login data
        PlayerPrefs.DeleteKey(USERNAME_KEY);
        PlayerPrefs.DeleteKey(LOGIN_STATUS_KEY);
        PlayerPrefs.Save();

        // Clear current username
        CurrentUsername = "";

        // Load login scene (assuming it's at index 0, adjust if needed)
        SceneManager.LoadScene("loginPanel");
    }

    #endregion

    #region PlayFab Callbacks

    private void OnLoginSuccess(LoginResult result)
    {
        // Get player profile to retrieve display name
        var request = new GetPlayerProfileRequest
        {
            PlayFabId = result.PlayFabId,
            ProfileConstraints = new PlayerProfileViewConstraints
            {
                ShowDisplayName = true
            }
        };

        PlayFabClientAPI.GetPlayerProfile(request, OnGetProfileSuccess, OnError);
    }

    private void OnGetProfileSuccess(GetPlayerProfileResult result)
    {
        CurrentUsername = result.PlayerProfile.DisplayName ?? "Player";
        SaveLoginData(CurrentUsername);
        MessageText.text = $"Welcome back, {CurrentUsername}!";
        Invoke(nameof(LoadNextScene), 1f);
    }

    private void OnGuestLoginSuccess(LoginResult result)
    {
        CurrentUsername = "Guest Player";
        SaveLoginData(CurrentUsername);
        MessageText.text = "Logged in as guest!";
        Invoke(nameof(LoadNextScene), 1f);
    }

    private void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        CurrentUsername = UsernameRegisterInput.text;
        SaveLoginData(CurrentUsername);
        StartCoroutine(RegisterSuccessSequence());
    }

    private IEnumerator RegisterSuccessSequence()
    {
        MessageText.text = "Account successfully created! Logging in...";
        yield return new WaitForSeconds(3f);
        LoadNextScene();
    }

    private void OnRecoverySuccess(SendAccountRecoveryEmailResult result)
    {
        openloginpage();
        MessageText.text = "Recovery mail sent";
    }

    private void OnErrorRecovery(PlayFabError result)
    {
        MessageText.text = "No email found";
    }

    private void OnError(PlayFabError error)
    {
        MessageText.text = error.ErrorMessage;
        Debug.Log(error.GenerateErrorReport());
    }

    #endregion

    #region UI Navigation

    public void openloginpage()
    {
        LoginPage.SetActive(true);
        RegisterPage.SetActive(false);
        RecoveryrPage.SetActive(false);
        TopText.text = "Login";
        MessageText.text = "";
        ClearAllInputs();
    }

    public void openregisterpage()
    {
        LoginPage.SetActive(false);
        RegisterPage.SetActive(true);
        RecoveryrPage.SetActive(false);
        TopText.text = "Register";
        MessageText.text = "";
        ClearAllInputs();
    }

    public void openrecoverypage()
    {
        LoginPage.SetActive(false);
        RegisterPage.SetActive(false);
        RecoveryrPage.SetActive(true);
        TopText.text = "Reset";
        MessageText.text = "";
        ClearAllInputs();
    }

    #endregion

    #region Helper Methods

    private void SaveLoginData(string username)
    {
        PlayerPrefs.SetString(USERNAME_KEY, username);
        PlayerPrefs.SetInt(LOGIN_STATUS_KEY, 1);
        PlayerPrefs.Save();
    }

    private void LoadNextScene()
    {
        SceneManager.LoadScene("start");
    }

    public void ClearAllInputs()
    {
        EmailLoginInput.text = "";
        PasswordLoginput.text = "";
        UsernameRegisterInput.text = "";
        EmailRegisterInput.text = "";
        PasswordRegisterinput.text = "";
        EmailRecoveryInput.text = "";
    }

    public void ClearLoginInputs()
    {
        EmailLoginInput.text = "";
        PasswordLoginput.text = "";
    }

    public void ClearRegisterInputs()
    {
        UsernameRegisterInput.text = "";
        EmailRegisterInput.text = "";
        PasswordRegisterinput.text = "";
    }

    #endregion
}