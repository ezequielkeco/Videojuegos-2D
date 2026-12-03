
using UnityEngine;

[DefaultExecutionOrder(100)]
public class Parallax : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform camara;

    [Header("Configuracion")]
    [Range(0f, 1f)]
    [SerializeField] private float factorParallax = 0.3f;

    private Vector3 posicionInicial;
    private float posicionInicialCamaraX;

    private void Start()
    {
        if (camara == null)
            return;

        posicionInicial = transform.position;
        posicionInicialCamaraX = camara.position.x;
    }

    private void LateUpdate()
    {
        if (camara == null)
            return;

        float desplazamientoX =
            camara.position.x - posicionInicialCamaraX;

        transform.position = new Vector3(
            posicionInicial.x + desplazamientoX * factorParallax,
            posicionInicial.y,
            posicionInicial.z
        );
    }
}
