using UnityEngine;

public class DiamondComponent : MonoBehaviour
{

    public enum DiamondType
    {
        RED,
        BLUE,
        YELLOW,
        GREEN
    };

    public DiamondType type;

    void Start()
    {
        if (type == null)
            Debug.LogWarning("Error Diamond " + transform.name + " without selected type");
    }

}
