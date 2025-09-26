using UnityEngine;

public class DayCycle : MonoBehaviour
{
    [Tooltip("Duración de un día completo en segundos (360° de rotación)")]
    [SerializeField] private float dayDurationInSeconds = 120f;

    // Velocidad de rotación calculada automáticamente
    private float rotationSpeed;

    void Start()
    {
        // Calcula cuántos grados por segundo debe rotar la luz
        rotationSpeed = 360f / dayDurationInSeconds;
    }

    void Update()
    {
        // Rota la luz alrededor del eje X para simular el sol moviéndose
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
