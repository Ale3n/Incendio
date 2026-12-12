
using UnityEngine;

public class SistemaIluminacionEmergencia : MonoBehaviour
{
    [Header("Luces normales del edificio")]
    [SerializeField] Light[] lucesNormales;

    bool emergenciaActivada = false;

    public void ActivarEmergencia()
    {
        if (emergenciaActivada) return;

        emergenciaActivada = true;

        // Apagar todas las luces normales.
        foreach (Light luz in lucesNormales)
        {
            if (luz != null)
            {
                luz.enabled = false; 
            }
        }

        // Encontrar todos los letreros de salida.
        SenalSalidaEmergencia[] senales =
            FindObjectsByType<SenalSalidaEmergencia>(
                FindObjectsSortMode.None
            );

        // Activar el parpadeo de todos los letreros.
        foreach (SenalSalidaEmergencia senal in senales)
        {
            senal.ActivarEmergencia();
        }

        Debug.Log("Iluminación normal apagada por emergencia.");
    }
}
