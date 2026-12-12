
using UnityEngine;

// Un foco de fuego. Se activa al comenzar la emergencia.
// Los incendios pequeños pueden apagarse con un extintor.
public class Fuego : MonoBehaviour
{
    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;

    [Header("Extintor")]
    [SerializeField] bool esGrande = false;
    [SerializeField] float segundosParaApagar = 2f;

    float progresoApagado;
    bool apagadoParaSiempre;

    bool encendido;
    SaludJugador jugadorDentro;

    public bool EsGrande => esGrande;

    void Awake()
    {
        luz.enabled = false;
    }

    // Se activa desde GestorEmergencia.
    public void Encender()
    {
        if (apagadoParaSiempre) return;

        encendido = true;

        llamas.Play();
        humo.Play();
        luz.enabled = true;
        sonido.Play();
    }

    // El extintor llama a este método mientras apunta al fuego.
    public void Rociar(float dt)
    {
        if (!encendido || esGrande || apagadoParaSiempre)
            return;

        progresoApagado += dt;

        if (progresoApagado >= segundosParaApagar)
        {
            Apagar();
        }
    }

    // Apaga definitivamente este incendio.
    void Apagar()
    {
        apagadoParaSiempre = true;
        encendido = false;
        jugadorDentro = null;

        llamas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        humo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        luz.enabled = false;
        sonido.Stop();

        Collider col = GetComponent<Collider>();

        if (col != null)
        {
            col.enabled = false;
        }

        Debug.Log("Incendio extinguido: " + gameObject.name);
    }

    void Update()
    {
        if (!encendido)
        {
            return;
        }

        // Parpadeo de la luz como una llama real.
        float ruido = Mathf.PerlinNoise(
            Time.time * velocidadParpadeo, 0f
        );

        luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);

        // Mientras el jugador siga dentro, lo mantiene en llamas.
        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }

    // Detecta cuando el jugador entra en el fuego.
    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();

        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }

    // Detecta cuando el jugador sale del fuego.
    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}
