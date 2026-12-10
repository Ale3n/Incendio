using UnityEngine;

public class ZonaSegura : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        var persona = other.GetComponentInParent<PersonaEvacuando>();
        if (persona != null)
        {
            GameManager.Instancia.PersonaSalvada(persona);
            return;
        }
        if (other.GetComponentInParent<ControladorPrimeraPersona>() != null)
            GameManager.Instancia.Terminar(true);
    }
}