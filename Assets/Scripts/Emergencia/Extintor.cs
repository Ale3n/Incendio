
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class Extintor : MonoBehaviour
{
    [Header("Configuración del extintor")]
    public bool loTiene = false;
    public Camera camara;
    public ParticleSystem chorro;
    public float alcance = 5f;

    // Recoger el extintor.
    public void Recoger()
    {
        loTiene = true;
        Debug.Log("¡Has recogido el extintor!");
    }

    void Update()
    {
        if (!loTiene || camara == null || chorro == null || Mouse.current == null)
            return;

        bool disparando = Mouse.current.leftButton.isPressed;

        // Activar o detener el chorro.
        if (disparando && !chorro.isPlaying)
        {
            chorro.Play();
        }

        if (!disparando && chorro.isPlaying)
        {
            chorro.Stop();
        }

        if (!disparando)
            return;

        // Lanzar un rayo desde la cámara.
        Ray rayo = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        var impactos = Physics.RaycastAll(
            rayo,
            alcance,
            ~0,
            QueryTriggerInteraction.Collide
        ).OrderBy(h => h.distance);

        foreach (var impacto in impactos)
        {
            // Ignorar al propio jugador.
            if (impacto.collider.GetComponentInParent<ControladorPrimeraPersona>() != null)
                continue;

            // Buscar el incendio.
            Fuego fuego = impacto.collider.GetComponentInParent<Fuego>();

            if (fuego != null)
            {
                fuego.Rociar(Time.deltaTime);
                break;
            }

            // Las paredes bloquean el chorro.
            if (!impacto.collider.isTrigger)
                break;
        }
    }
}
