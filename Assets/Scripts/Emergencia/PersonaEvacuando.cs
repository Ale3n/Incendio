
using UnityEngine;
using UnityEngine.AI;

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;
    [SerializeField] float toleranciaLlegada = 0.25f;

    NavMeshAgent agente;
    PersonaMovimientoAleatorio movimientoAleatorio;

    Vector3 positionCuerpo;

    bool detenidoEnPuntoEncuentro = false;
    bool evacuando = false;

    public bool EstaDetenidaEnPuntoEncuentro =>
        detenidoEnPuntoEncuentro;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        movimientoAleatorio =
            GetComponent<PersonaMovimientoAleatorio>();

        if (cuerpo != null)
            positionCuerpo = cuerpo.localPosition;
    }

    public void Evacuar()
    {
        if (detenidoEnPuntoEncuentro)
            return;

        if (puntoEncuentro == null ||
            agente == null ||
            !agente.enabled ||
            !agente.isOnNavMesh)
        {
            Debug.LogWarning("No se puede evacuar: " + name);
            return;
        }

        evacuando = true;

        // Impide que vuelva a funcionar el movimiento aleatorio.
        if (movimientoAleatorio != null)
            movimientoAleatorio.BloquearMovimientoAleatorio();

        agente.isStopped = false;

        agente.SetDestination(puntoEncuentro.position);
    }

    void Update()
    {
        if (evacuando &&
            !detenidoEnPuntoEncuentro &&
            agente.enabled &&
            agente.isOnNavMesh &&
            !agente.pathPending)
        {
            bool llego = false;

            if (agente.hasPath &&
                agente.remainingDistance <=
                agente.stoppingDistance + toleranciaLlegada)
            {
                llego = true;
            }

            // Comprobación adicional por si Unity limpia la ruta al llegar.
            if (!agente.hasPath &&
                Vector3.Distance(
                    transform.position,
                    puntoEncuentro.position) <=
                    Mathf.Max(0.5f, agente.stoppingDistance +
                    toleranciaLlegada))
            {
                llego = true;
            }

            if (llego)
                DetenerEnPuntoEncuentro();
        }

        // Rebote visual al caminar.
        if (cuerpo != null && agente != null)
        {
            float rapidez = agente.velocity.magnitude /
                Mathf.Max(agente.speed, 0.01f);

            float rebote = Mathf.Abs(
                Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)
            ) * alturaRebote * rapidez;

            cuerpo.localPosition =
                positionCuerpo + Vector3.up * rebote;
        }
    }

    public void DetenerEnPuntoEncuentro()
    {
        if (detenidoEnPuntoEncuentro || !evacuando)
            return;

        detenidoEnPuntoEncuentro = true;
        evacuando = false;

        // Bloqueo definitivo del movimiento aleatorio.
        if (movimientoAleatorio != null)
            movimientoAleatorio.BloquearMovimientoAleatorio();

        if (agente != null &&
            agente.enabled &&
            agente.isOnNavMesh)
        {
            agente.isStopped = true;
            agente.ResetPath();
            agente.velocity = Vector3.zero;
        }

        if (GameManager.Instancia != null)
            GameManager.Instancia.PersonaSalvada(this);

        Debug.Log(name + " llegó al punto de encuentro. Persona salvada.");
    }
}
