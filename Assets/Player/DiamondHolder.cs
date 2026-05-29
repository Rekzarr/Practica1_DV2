using Unity.VisualScripting;
using UnityEngine;

public class HolderObject : MonoBehaviour
{
    DiamondComponent diamondComponent;
    Transform holderPosition;

    void Start()
    {
        holderPosition = transform.Find("HolderPosition");

        if (holderPosition == null)
        {
            Debug.LogWarning("HolderObject, holder position not founded.");
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        DiamondComponent tmp = other.GetComponent<DiamondComponent>();
        if (diamondComponent == null && tmp != null)
        {
            diamondComponent = tmp;
            diamondComponent.transform.parent = holderPosition;
            diamondComponent.transform.localPosition = Vector3.zero;
        }
    }

    public DiamondComponent GetDiamond()
    {
        if (diamondComponent != null)
        {
            DiamondComponent tmp = diamondComponent;
            diamondComponent = null;
            return tmp;
        }

        return null;
    }
}
