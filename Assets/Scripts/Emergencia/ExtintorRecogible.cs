
using UnityEngine;
using UnityEngine.InputSystem;

public class ExtintorRecogible : MonoBehaviour
{
    bool cerca;
    Extintor extintor;

    void OnTriggerEnter(Collider otro)
    {
        extintor = otro.GetComponentInParent<Extintor>();

        if (extintor != null)
        {
            cerca = true;
            Debug.Log("Extintor disponible. Presiona E para recogerlo.");
        }
    }

    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponentInParent<Extintor>() == extintor)
        {
            cerca = false;
            extintor = null;
        }
    }

    void Update()
    {
        if (cerca &&
            extintor != null &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            extintor.Recoger();

            gameObject.SetActive(false);

            Debug.Log("Extintor recogido correctamente.");
        }
    }
}
