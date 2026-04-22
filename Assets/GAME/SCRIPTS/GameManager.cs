using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float tiempoRestante = 60f;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoPuntaje;

    private int puntajeActual = 0;
    private bool juegoActivo = true;
    private PlayFabManager playFabManager;

    void Start()
    {
        Application.targetFrameRate = 60;
        playFabManager = FindFirstObjectByType<PlayFabManager>();
        ActualizarTextoPuntaje();
    }

    void Update()
    {
        if (!juegoActivo) return;

        tiempoRestante -= Time.deltaTime;
        if (textoTiempo != null) textoTiempo.text = "Tiempo: " + Mathf.Max(0, tiempoRestante).ToString("F0");

        if (tiempoRestante <= 0)
        {
            TerminarJuego();
        }
    }

    public void RecolectarTicket()
    {
        if (!juegoActivo) return;

        puntajeActual++;
        ActualizarTextoPuntaje();
    }

    public void AgregarTiempo(float tiempoExtra)
    {
        tiempoRestante += tiempoExtra;
    }

    private void ActualizarTextoPuntaje()
    {
        if (textoPuntaje != null) textoPuntaje.text = "Puntaje: " + puntajeActual;
    }

    private void TerminarJuego()
    {
        juegoActivo = false;
        Time.timeScale = 0;

        Debug.Log("[GameManager] Tiempo agotado. Enviando puntaje final a PlayFab.");

        if (playFabManager != null)
        {
            playFabManager.UpdateScore(puntajeActual);
        }
        else
        {
            Debug.LogError("[GameManager] No se encontro PlayFabManager para actualizar el puntaje.");
        }
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}