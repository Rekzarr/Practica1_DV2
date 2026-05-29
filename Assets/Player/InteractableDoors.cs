using UnityEngine;

public class InteractableDoors : MonoBehaviour, IInteractable
{
    [SerializeField] public GameObject leftDoor;
    [SerializeField] public GameObject rightDoor;

    
    public void Interact(GameObject playerInteract)
    {
        leftDoor.transform.parent = transform.parent;
        rightDoor.transform.parent = transform.parent;

        DoorOpener leftDoorOpener = leftDoor.AddComponent<DoorOpener>();
        DoorOpener rightDoorOpener = rightDoor.AddComponent<DoorOpener>();

        leftDoorOpener.invertedDegrees = true;
        rightDoorOpener.invertedDegrees = false;
        
        Destroy(gameObject);
    }

}
