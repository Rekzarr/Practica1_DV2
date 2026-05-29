using UnityEngine;
using UnityEngine.InputSystem;

public class DetectorInteractable : MonoBehaviour
{
    [Header("Configuración de Detección")]
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private float sphereRadius = 0.3f;
    [SerializeField] private LayerMask interactableLayer;

    [Header("Interfaz de Usuario")]
    [SerializeField] private GameObject interactionUI; // Arrastra aquí tu texto de TMP

    [Header("Elementos auxiliares")]
    [SerializeField] private IInteractable currentInteractable; // Guarda el objeto que estamos mirando
    [SerializeField] private Transform cameraTransform;


    void Start()
    {
        cameraTransform = GetComponentInChildren<Camera>().transform;
    }


    void Update()
    {

        CheckForInteractable();

        // Solo si hay un objeto válido en la mira Y se presiona la tecla E
        if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact(this.gameObject);
        }
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(transform.position, cameraTransform.forward);
        RaycastHit hit;

        // Lanzamiento continuo de la esfera
        if (Physics.SphereCast(ray, sphereRadius, out hit, interactionDistance, interactableLayer))
        {
            // Comprobamos si el objeto tiene la interfaz requerida
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                // Si encontramos un interactuable, lo guardamos y activamos la UI
                currentInteractable = interactable;
                interactionUI.SetActive(true);
            }
        }
        else
        {
            // Si el SphereCast no golpea nada o el objeto no es interactuable, limpiamos todo
            ClearInteraction();
        }
    }

    private void ClearInteraction()
    {
        currentInteractable = null;
        interactionUI.SetActive(false); // Oculta el texto
    }

    private void OnDrawGizmosSelected()
    {
        // avoiding error log when working
        if (cameraTransform == null) return; 

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(cameraTransform.position + cameraTransform.forward * interactionDistance, sphereRadius);
    }

    public void OnDisparar(InputValue value)
    {
        if (value.isPressed && currentInteractable != null)
        {
            Debug.Log("Interactuado!");
        }
    }

}
