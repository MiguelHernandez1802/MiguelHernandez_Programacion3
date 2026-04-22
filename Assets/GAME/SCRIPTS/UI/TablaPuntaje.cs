using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;

public class TablaPuntaje : MonoBehaviour
{
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI scoreText;
    public RawImage avatarImage;

    public void Setup(int rank, string playerName, int score, string avatarUrl, bool isLoggedUser)
    {
        rankText.text = rank.ToString();
        nameText.text = playerName;
        scoreText.text = score.ToString();

        if (!string.IsNullOrEmpty(avatarUrl))
        {
            StartCoroutine(DownloadAvatar(avatarUrl));
        }
        else
        {
            if (!isLoggedUser)
            {
                avatarImage.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator DownloadAvatar(string url)
    {
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Texture2D texture = DownloadHandlerTexture.GetContent(request);
            avatarImage.texture = texture;
            avatarImage.gameObject.SetActive(true);
        }
    }
}