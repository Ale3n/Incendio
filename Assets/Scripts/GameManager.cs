using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;
    enum Estado { Bienvenida, Jugando, Terminado }
    Estado estado = Estado.Bienvenida;

    [Header("Reglas")]
    public float duracion = 180f;
    public int puntosIniciales = 100;
    public int penalizacionPorPersona = 5;
    public int penalizacionTiempo = 10;
    public float segundosRestantesParaPenalizar = 120f;
    public int puntosParaExito = 50;

    [Header("UI")]
    public GameObject panelBienvenida;
    public GameObject panelResultados;
    public TMP_Text textoTiempo;
    public TMP_Text textoResultados;

    [Header("Referencias")]
    public ControladorPrimeraPersona jugador;
    public UnityEvent alPulsarAlarma; // aquí arrastras fuego, humo, luces...

    PersonaEvacuando[] personas;
    HashSet<PersonaEvacuando> salvadas = new HashSet<PersonaEvacuando>();
    float restante;
    int puntos;
    bool penalizado;
    public bool AlarmaActiva { get; private set; }

    void Awake()
    {
        Instancia = this;
        personas = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);
        // En Unity antiguo usa: FindObjectsOfType<PersonaEvacuando>();
        Time.timeScale = 0f;
        jugador.enabled = false;
        panelBienvenida.SetActive(true);
        panelResultados.SetActive(false);
        puntos = puntosIniciales;
        restante = duracion;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        switch (estado)
        {
            case Estado.Bienvenida:
                if (kb.enterKey.wasPressedThisFrame) Iniciar();
                break;

            case Estado.Jugando:
                restante -= Time.deltaTime;
                ActualizarTiempo();

                if (!penalizado && restante <= segundosRestantesParaPenalizar)
                {
                    penalizado = true;
                    puntos -= penalizacionTiempo;
                }
                if (!AlarmaActiva && kb.fKey.wasPressedThisFrame) ActivarAlarma();
                if (restante <= 0f) Terminar(false);
                break;

            case Estado.Terminado:
                if (kb.rKey.wasPressedThisFrame)
                {
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                }
                break;
        }
    }

    void Iniciar()
    {
        estado = Estado.Jugando;
        panelBienvenida.SetActive(false);
        jugador.enabled = true;
        Time.timeScale = 1f;
    }

    void ActivarAlarma()
    {
        AlarmaActiva = true;
        alPulsarAlarma.Invoke();
        foreach (var p in personas)
        {
            var atrapada = p.GetComponent<PersonaAtrapada>();
            if (atrapada != null) atrapada.Atrapar();
            else p.Evacuar();
        }
    }

    public void PersonaSalvada(PersonaEvacuando p)
    {
        if (estado == Estado.Jugando) salvadas.Add(p);
    }

    public void Terminar(bool jugadorLlego)
    {
        if (estado != Estado.Jugando) return;
        estado = Estado.Terminado;
        Time.timeScale = 0f;
        jugador.enabled = false;

        int noSalvadas = personas.Length - salvadas.Count;
        puntos = Mathf.Max(0, puntos - noSalvadas * penalizacionPorPersona);
        bool exito = jugadorLlego && puntos >= puntosParaExito;
        float usado = duracion - Mathf.Max(0, restante);

        panelResultados.SetActive(true);
        textoResultados.text =
            (exito ? "EVACUACIÓN EXITOSA" : "SIMULACRO FALLIDO") + "\n\n" +
            "Personas salvadas: " + salvadas.Count + " / " + personas.Length + "\n" +
            "Tiempo: " + Formato(usado) + "\n" +
            "Puntos: " + puntos + "\n\n" +
            "Pulsa R para reiniciar";
    }

    void ActualizarTiempo() { textoTiempo.text = Formato(Mathf.Max(0, restante)); }

    string Formato(float s)
    {
        int m = Mathf.FloorToInt(s / 60f);
        int seg = Mathf.FloorToInt(s % 60f);
        return m.ToString("00") + ":" + seg.ToString("00");
    }
}