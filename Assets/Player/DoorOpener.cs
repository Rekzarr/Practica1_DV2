using System.Collections;
using UnityEngine;

public class DoorOpener : MonoBehaviour
{

    [Tooltip("El objeto alrededor del cual rotaremos")]
    public Transform centroDeRotacion;

    [Tooltip("El eje de rotación (por ejemplo, Vector3.up para el eje Y)")]
    public Vector3 ejeDeRotacion = Vector3.up;

    [Tooltip("Duración del giro en segundos")]
    public float duracion = 4f;

    public float degrees = 90f;
    public bool invertedDegrees;

    // dont use Awake
    void Start()
    {
        Debug.Log(invertedDegrees);
        if (invertedDegrees)
            degrees *= -1f;
        centroDeRotacion = transform.GetChild(0).transform;
        StartCoroutine(RotateAroundTarget(degrees, duracion));
    }


    private IEnumerator RotateAroundTarget(float degrees, float time)
    {        
        float elapsedTime = 0f;
        float degreesRotated = 0f;

        while (elapsedTime < time)
        {
            // Calcula cuánto debemos rotar en este frame ($t$ en el tiempo)
            float step = (degrees / time) * Time.deltaTime;
            
            // Usamos Transform.RotateAround para orbitar alrededor del objetivo en el eje Y
            transform.RotateAround(centroDeRotacion.position, Vector3.up, step);
            
            elapsedTime += Time.deltaTime;
            degreesRotated += Mathf.Abs(step);

            yield return null;
        }

        // Asegurarnos de que el ángulo final sea exacto por si hubo discrepancias
        float remainingDegrees = Mathf.Abs(degrees) - degreesRotated;
        if (remainingDegrees > 0f)
        {
            float finalStep = Mathf.Sign(degrees) * remainingDegrees;
            transform.RotateAround(centroDeRotacion.position, Vector3.up, finalStep);
        }
        
        Destroy(this);
    }

}

    // private IEnumerator Rotar90GradosRoutine()
    // {
    //     Debug.Log("Started rotation");
        
    //     float anguloAcumulado = 0f;
    //     float velocidadAngular = degrees / duracion;

    //     while ( Mathf.Abs(anguloAcumulado) < Mathf.Abs(degrees))
    //     {
    //         // Calculamos cuánto debemos rotar en este fotograma
    //         float anguloDelFrame = velocidadAngular * Time.deltaTime;

    //         // Si nos pasamos de los 90 grados, ajustamos para no pasarnos
    //         if (anguloAcumulado + anguloDelFrame > degrees)
    //         {
    //             anguloDelFrame = degrees - anguloAcumulado;
    //         }

    //         // Aplicamos la rotación alrededor del centro y eje
    //         transform.RotateAround(centroDeRotacion.position, ejeDeRotacion, anguloDelFrame);

    //         anguloAcumulado += anguloDelFrame;

    //         // Esperamos al siguiente fotograma
    //         yield return null;
    //     }
        
    //     Destroy(this);
    // }





    // public Transform pivotPoint;

    // public float gradesToRotate = 90f;

    // public float duration = 4f;


    // IEnumerator RotarRutina()
    // {
    //     Quaternion initialRotation = transform.rotation;
    //     Quaternion finalRotation = initialRotation * Quaternion.Euler(0, gradesToRotate, 0);

    //     float timePassed = 0f;

    //     float angled = 0f;
    //     float velocity = 90f / duration;


    //     while (timePassed < duration)
    //     {
    //         float frameRotation = velocity * Time.deltaTime;

    //         if (angled + frameRotation > 90f)
    //         {
    //             frameRotation = 90f;
    //         }

    //         // rotation arround
    //         transform.RotateAround(pivotPoint.position, Vector3.up, frameRotation);

    //         timePassed += Time.deltaTime;

    //         // wait to next frame
    //         yield return null;
    //     }

    //     // fixed ended
    //     transform.rotation = finalRotation;
    //     Destroy(this);
    // }
    