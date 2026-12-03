
using UnityEngine;

public class SeguimientoCamara : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform personaje;

    [Header("Configuracion")]
    [SerializeField] private float suavizado = 0.2f;
    [SerializeField] private float anticipacion = 2f;

    private Vector3 velocidad = Vector3.zero;
    private float offsetX;
    private float posicionAnteriorX;

    private void Start()
    {
        if (personaje == null)
            return;

        offsetX = transform.position.x - personaje.position.x;
        posicionAnteriorX = personaje.position.x;
    }

    private void LateUpdate()
    {
        if (personaje == null)
            return;

        float movimientoX = personaje.position.x - posicionAnteriorX;

        if (movimientoX > 0.001f)
        {
            offsetX = anticipacion;
        }
        else if (movimientoX < -0.001f)
        {
            offsetX = -anticipacion;
        }

        Vector3 posicionObjetivo = new Vector3(
            personaje.position.x + offsetX,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionObjetivo,
            ref velocidad,
            suavizado
        );

        posicionAnteriorX = personaje.position.x;
    }
}
