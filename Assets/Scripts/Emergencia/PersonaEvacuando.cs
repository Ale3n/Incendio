using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;

    NavMeshAgent agente;
    Vector3 positionCuerpo;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        positionCuerpo = cuerpo.localPosition;
    }
    //void Start() { Evacuar(); }

    public void Evacuar()
    {
        //agente.speed = 0.5f;
        //agente.acceleration = 8f;
        agente.SetDestination(puntoEncuentro.position);
    }

    void Update()
    {
        float rapidez = agente.velocity.magnitude / agente.speed;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;      
        cuerpo.localPosition = positionCuerpo + Vector3.up * rebote;
    }
}
