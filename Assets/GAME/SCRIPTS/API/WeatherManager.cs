using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using SimpleJSON;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class WeatherManager : MonoBehaviour
{
    [SerializeField] private WeatherData[] weatherDatas;
    [SerializeField] private UnitType unitType;
    [SerializeField] Light mainLight;

    [SerializeField] private Volume globalVolume;
    private Bloom bloom;
    private Vignette vignette;

    private float targetBloomIntensity = 0f;
    private float targetVignetteIntensity = 0f;
    [SerializeField] private float transition = 0.5f;

    [Header("UI Clima")]
    [SerializeField] private TextMeshProUGUI textoCiudad;

    public string apiURL;
    private string appID = "ebba2fdf390a431f6a1f1bd13ea3cfe9";
    private string rawJson;

    void Start()
    {
        if (globalVolume != null && globalVolume.profile != null)
        {
            globalVolume.profile.TryGet(out bloom);
            globalVolume.profile.TryGet(out vignette);

            if (bloom != null) targetBloomIntensity = bloom.intensity.value;
            if (vignette != null) targetVignetteIntensity = vignette.intensity.value;
        }

        StartCoroutine(WeatherRoutine());
    }

    void Update()
    {
        if (bloom != null)
        {
            bloom.intensity.value = Mathf.Lerp(bloom.intensity.value, targetBloomIntensity, Time.deltaTime * transition);
        }

        if (vignette != null)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, targetVignetteIntensity, Time.deltaTime * transition);
        }
    }

    IEnumerator WeatherRoutine()
    {
        while (true)
        {
            int randomIndex = UnityEngine.Random.Range(0, weatherDatas.Length);
            SetURL(weatherDatas[randomIndex]);
            yield return StartCoroutine(RetrieveWeatherData(randomIndex));
            yield return new WaitForSeconds(15f);
        }
    }

    public void SetURL(WeatherData Data)
    {
        apiURL = "https://api.openweathermap.org/data/3.0/onecall?" +
            $"lat={Data.latitude}&" +
            $"lon={Data.longitude}&" +
            $"appid={appID}&" +
            $"units={(unitType == 0 ? "standard" : (int)unitType == 1 ? "imperial" : "metric")}&" +
            $"exclude=minutely,hourly,daily,alerts";
    }

    IEnumerator RetrieveWeatherData(int index)
    {
        UnityWebRequest request = new UnityWebRequest(apiURL);
        request.downloadHandler = new DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.Log(request.error);
        }
        else
        {
            rawJson = request.downloadHandler.text;
            DecodeJson(index);
        }
    }

    private void DecodeJson(int index)
    {
        var currentWeather = JSON.Parse(rawJson);
        weatherDatas[index].timezone = currentWeather["timezone"].Value;
        weatherDatas[index].temp = float.Parse(currentWeather["current"]["temp"].Value);
        weatherDatas[index].description = currentWeather["current"]["weather"][0]["description"].Value;

        ChangeWeather(index);
    }

    private void ChangeWeather(int index)
    {
        if (textoCiudad != null)
        {
            textoCiudad.text = "Clima actual: " + weatherDatas[index].location;
        }

        float currentTemp = weatherDatas[index].temp;

        if (currentTemp < 0f)
        {
            mainLight.colorTemperature = 15000f;
            targetBloomIntensity = 60f;
            targetVignetteIntensity = 0.6f;
        }
        else if (currentTemp < 10f)
        {
            mainLight.colorTemperature = 10000f;
            targetBloomIntensity = 30f;
            targetVignetteIntensity = 0.5f;
        }
        else if (currentTemp < 20f)
        {
            mainLight.colorTemperature = 7000f;
            targetBloomIntensity = 5f;
            targetVignetteIntensity = 0.35f;
        }
        else if (currentTemp < 30f)
        {
            mainLight.colorTemperature = 4500f;
            targetBloomIntensity = 1f;
            targetVignetteIntensity = 0.2f;
        }
        else
        {
            mainLight.colorTemperature = 2000f;
            targetBloomIntensity = 40f;
            targetVignetteIntensity = 0.1f;
        }
    }
}

public enum UnitType
{
    Standar, Imperial, Metric
}

[Serializable]
public struct WeatherData
{
    public string location;
    public float latitude;
    public float longitude;
    public string timezone;
    public float temp;
    public string description;
}