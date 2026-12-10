using UnityEngine;
using UnityEngine.InputSystem;

public class PersonaAtrapada : MonoBehaviour
{
    public GameObject madera;
    public float distanciaInteraccion = 2.5f;
    bool bloqueada;
    PersonaEvacuando persona;
    Transform jugador;

    void Awake()
    {
        persona = GetComponent<PersonaEvacuando>();
        if (madera) madera.SetActive(false);
    }

    void Start()
    {
        var c = FindFirstObjectByType<ControladorPrimeraPersona>();
        if (c) jugador = c.transform;
    }

    public void Atrapar()
    {
        bloqueada = true;
        if (madera) madera.SetActive(true);
    }

    void Update()
    {
        if (!bloqueada || jugador == null || Keyboard.current == null) return;
        if (Keyboard.current.eKey.wasPressedThisFrame &&
            Vector3.Distance(transform.position, jugador.position) <= distanciaInteraccion)
        {
            bloqueada = false;
            if (madera) madera.SetActive(false);
            persona.Evacuar();
        }
    }
}