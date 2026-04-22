using PlayFab;
using PlayFab.ClientModels;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class PlayFabManager : MonoBehaviour
{
    [Header("UI Autenticacion")]
    [SerializeField] private GameObject panelAutenticacion;

    [Header("Create Account")]
    [SerializeField] private TMP_InputField CAEmailInput;
    [SerializeField] private TMP_InputField CAUsernameInput;
    [SerializeField] private TMP_InputField CAPasswordInput;
    [SerializeField] private TMP_InputField CAAvatarUrlInput;

    [Header("Login")]
    [SerializeField] private TMP_InputField LogUsernameInput;
    [SerializeField] private TMP_InputField LogPasswordInput;
    [SerializeField] private int passwordMin;

    [Header("Leaderboard UI")]
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private Transform rowsParent;

    private string loggedInPlayFabId;

    void Start()
    {
        Time.timeScale = 0f;

        if (string.IsNullOrEmpty(PlayFabSettings.DeveloperSecretKey))
        {
            PlayFabSettings.DeveloperSecretKey = "14JGAQROZSPJ9EW7PGISK6PX3CJ8DZY75SNK3SDNHTRJ3ODBB9";
        }
        if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
        {
            PlayFabSettings.TitleId = "13FC50";
        }
    }

    public void RegisterUser()
    {
        if (CAPasswordInput.text.Length < passwordMin)
        {
            return;
        }

        var request = new RegisterPlayFabUserRequest()
        {
            Username = CAUsernameInput.text,
            Email = CAEmailInput.text,
            Password = CAPasswordInput.text,
            RequireBothUsernameAndEmail = false
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, RegisterUserSuccess, OnError);
    }

    public void RegisterUserSuccess(RegisterPlayFabUserResult result)
    {
        var profileRequest = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = CAUsernameInput.text
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(profileRequest, res =>
        {
            if (!string.IsNullOrEmpty(CAAvatarUrlInput.text))
            {
                var avatarRequest = new UpdateAvatarUrlRequest
                {
                    ImageUrl = CAAvatarUrlInput.text
                };

                PlayFabClientAPI.UpdateAvatarUrl(avatarRequest, avatarRes =>
                {
                    ProcederAlLoginAutomatico();
                }, OnError);
            }
            else
            {
                ProcederAlLoginAutomatico();
            }

        }, OnError);
    }

    private void ProcederAlLoginAutomatico()
    {
        LogUsernameInput.text = CAUsernameInput.text;
        LogPasswordInput.text = CAPasswordInput.text;
        LoginWithPlayfab();
    }

    public void LoginWithPlayfab()
    {
        var request = new LoginWithPlayFabRequest()
        {
            Username = LogUsernameInput.text,
            Password = LogPasswordInput.text
        };
        PlayFabClientAPI.LoginWithPlayFab(request, OnLoginSuccess, OnError);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        loggedInPlayFabId = result.PlayFabId;

        if (panelAutenticacion != null)
        {
            panelAutenticacion.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void UpdateScore(int finalScore)
    {
        Debug.Log("[PlayFab] Subiendo puntaje final...");
        var request = new UpdatePlayerStatisticsRequest()
        {
            Statistics = new List<StatisticUpdate>()
            {
                new StatisticUpdate
                {
                    StatisticName = "Score",
                    Value = finalScore
                }
            }
        };
        PlayFabClientAPI.UpdatePlayerStatistics(request, OnUpdateStatisticSuccess, OnError);
    }

    private void OnUpdateStatisticSuccess(UpdatePlayerStatisticsResult result)
    {
        Debug.Log("[PlayFab] Puntaje guardado. Esperando 2 segundos a que el servidor actualice la tabla...");
        StartCoroutine(WaitAndGetLeaderboard());
    }

    private System.Collections.IEnumerator WaitAndGetLeaderboard()
    {
        yield return new WaitForSecondsRealtime(2f);
        GetLeaderboard();
    }

    public void GetLeaderboard()
    {
        var request = new GetLeaderboardRequest()
        {
            StatisticName = "Score",
            StartPosition = 0,
            MaxResultsCount = 100,
            ProfileConstraints = new PlayerProfileViewConstraints()
            {
                ShowDisplayName = true,
                ShowAvatarUrl = true
            }
        };
        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnError);
    }

    private void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {
        Debug.Log("[PlayFab] Datos recibidos. Mostrando panel de Leaderboard.");
        if (leaderboardPanel != null) leaderboardPanel.SetActive(true);

        foreach (Transform child in rowsParent)
        {
            Destroy(child.gameObject);
        }

        foreach (var item in result.Leaderboard)
        {
            GameObject newRow = Instantiate(rowPrefab, rowsParent);
            TablaPuntaje fila = newRow.GetComponent<TablaPuntaje>();

            bool isLoggedUser = item.PlayFabId == loggedInPlayFabId;
            string displayName = item.Profile != null ? item.Profile.DisplayName : "Jugador";
            string avatarUrl = item.Profile != null ? item.Profile.AvatarUrl : string.Empty;

            fila.Setup(item.Position + 1, displayName, item.StatValue, avatarUrl, isLoggedUser);
        }
    }

    public void OnError(PlayFabError error)
    {
        Debug.LogError(error.GenerateErrorReport());
    }
}