using System;
using UnityEngine;
using TMPro;

public class CronometerScore : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoSombreros; // NUEVO: texto para sombreros correctos

    private float tiempo;

    public static CronometerScore Instance; // Singleton para acceso desde otros scripts

    // Announced every time the number of correct hats is shown, so the board can react to it
    public event Action<int> HatsChanged;

    private void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        int minutos = Mathf.FloorToInt(tiempo / 60F);
        int segundos = Mathf.FloorToInt(tiempo % 60F);
        textoTiempo.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }

    public void ActualizarSombreros(int cantidad)
    {
        if (textoSombreros != null)
        {
            textoSombreros.text = $"{cantidad}/5";
        }

        HatsChanged?.Invoke(cantidad);
    }
}
