
using UnityEngine;

public class ZonaSegura : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Detectar personas que están evacuando.
        PersonaEvacuando persona =
            other.GetComponentInParent<PersonaEvacuando>();

        if (persona != null && !persona.EstaDetenidaEnPuntoEncuentro)
        {
            persona.DetenerEnPuntoEncuentro();
            return;
        }

        // Detectar al jugador.
        ControladorPrimeraPersona jugador =
            other.GetComponentInParent<ControladorPrimeraPersona>();

        if (jugador != null && GameManager.Instancia != null)
        {
            GameManager.Instancia.Terminar(true);
        }
    }
}
