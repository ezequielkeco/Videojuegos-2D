
using UnityEngine;

public class SeguimientoCamara : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform personaje;

    [Header("Configuracion")]
    [SerializeField] private float suavizado = 0.2f;

    private Vector3 velocidad = Vector3.zero;

    private void LateUpdate()
    {
        if (personaje == null)
            return;

        Vector3 posicionObjetivo = new Vector3(
            personaje.position.x,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionObjetivo,
            ref velocidad,
            suavizado
        );
    }
}
