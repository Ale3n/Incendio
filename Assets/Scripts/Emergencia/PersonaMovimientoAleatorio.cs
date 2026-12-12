
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PersonaMovimientoAleatorio : MonoBehaviour
{
    [Header("Movimiento aleatorio")]
    [SerializeField] float radioMovimiento = 4f;
    [SerializeField] float esperaMinima = 1f;
    [SerializeField] float esperaMaxima = 3f;
    [SerializeField] float distanciaLlegada = 0.5f;

    NavMeshAgent agente;
    PersonaEvacuando personaEvacuando;

    Vector3 posicionInicial;
    float siguienteMovimiento;

    bool evacuando = false;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        personaEvacuando = GetComponent<PersonaEvacuando>();
    }

    void Start()
    {
        posicionInicial = transform.position;

        if (agente.isOnNavMesh)
        {
            ElegirDestinoAleatorio();
        }
        else
        {
            Debug.LogWarning("Persona fuera del NavMesh: " + name);
        }
    }

    void Update()
    {
        if (evacuando || !agente.enabled || !agente.isOnNavMesh)
            return;

        if (personaEvacuando != null &&
            personaEvacuando.EstaDetenidaEnPuntoEncuentro)
            return;

        if (agente.pathPending)
            return;

        if (Time.time < siguienteMovimiento)
            return;

        if (!agente.hasPath ||
            agente.remainingDistance <= Mathf.Max(
                agente.stoppingDistance,
                distanciaLlegada))
        {
            ElegirDestinoAleatorio();
        }
    }

    void ElegirDestinoAleatorio()
    {
        for (int i = 0; i < 12; i++)
        {
            Vector2 desplazamiento =
                Random.insideUnitCircle * radioMovimiento;

            Vector3 candidato = posicionInicial +
                new Vector3(desplazamiento.x, 0,
                            desplazamiento.y);

            if (NavMesh.SamplePosition(
                candidato,
                out NavMeshHit hit,
                2f,
                agente.areaMask))
            {
                NavMeshPath camino = new NavMeshPath();

                if (agente.CalculatePath(hit.position, camino) &&
                    camino.status == NavMeshPathStatus.PathComplete)
                {
                    agente.SetDestination(hit.position);

                    siguienteMovimiento = Time.time +
                        Random.Range(esperaMinima, esperaMaxima);

                    return;
                }
            }
        }

        siguienteMovimiento = Time.time + 1f;
    }

    // Bloquea definitivamente el movimiento aleatorio.
    public void BloquearMovimientoAleatorio()
    {
        evacuando = true;
    }

    public void IniciarEvacuacion()
    {
        if (evacuando)
            return;

        evacuando = true;

        if (personaEvacuando != null)
        {
            personaEvacuando.Evacuar();
        }
    }
}
