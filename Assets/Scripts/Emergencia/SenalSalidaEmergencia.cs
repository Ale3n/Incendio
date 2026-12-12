
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class SenalSalidaEmergencia : MonoBehaviour
{
    [Header("Colores de la señal")]

    [SerializeField] Color colorNormal =
        new Color(0.05f, 1f, 0.2f, 1f);

    [SerializeField] Color colorApagado =
        new Color(0f, 0.02f, 0f, 1f);

    [SerializeField] Color colorBrillante =
        new Color(0.1f, 2f, 0.3f, 1f);

    [Header("Velocidad del parpadeo")]
    [SerializeField] float velocidadParpadeo = 2f;

    Renderer objetivo;
    MaterialPropertyBlock bloque;

    bool emergencia = false;

    static readonly int ColorSenalID =
        Shader.PropertyToID("_ColorSenal");

    void Awake()
    {
        objetivo = GetComponent<Renderer>();
        bloque = new MaterialPropertyBlock();

        AplicarColor(colorNormal);
    }

    public void ActivarEmergencia()
    {
        emergencia = true;
    }

    void Update()
    {
        if (!emergencia)
            return;

        bool encendida =
            Mathf.Sin(Time.time * velocidadParpadeo * Mathf.PI * 2f) >= 0f;

        Color colorActual =
            encendida ? colorBrillante : colorApagado;

        AplicarColor(colorActual);
    }

    void AplicarColor(Color color)
    {
        objetivo.GetPropertyBlock(bloque);

        bloque.SetColor(ColorSenalID, color);

        objetivo.SetPropertyBlock(bloque);
    }
}
