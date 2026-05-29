using UnityEngine;

public class PeanaController : MonoBehaviour, IInteractable
{

    public GameObject diamond;

    public GameObject redDiamond;
    public GameObject blueDiamond;
    public GameObject yellowDiamond;
    public GameObject greenDiamond;

    private void Start()
    {
        diamond.SetActive(false);

        redDiamond.SetActive(false);
        blueDiamond.SetActive(false);
        yellowDiamond.SetActive(false);
        greenDiamond.SetActive(false);
    }

    public void Interact(GameObject playerInteract)
    {
        HolderObject holder = playerInteract.GetComponent<HolderObject>();
        if (holder == null) return;

        DiamondComponent diamond = holder.GetDiamond();
        if (diamond == null) return;

        switch (diamond.type)
        {
            case DiamondComponent.DiamondType.RED:
                redDiamond.SetActive(true);
                break;
            case DiamondComponent.DiamondType.BLUE:
                blueDiamond.SetActive(true);
                break;
            case DiamondComponent.DiamondType.YELLOW:
                yellowDiamond.SetActive(true);
                break;
            case DiamondComponent.DiamondType.GREEN:
                greenDiamond.SetActive(true);
                break;
        }

        Destroy(diamond.gameObject);

        if (redDiamond.activeSelf &&
            blueDiamond.activeSelf &&
            yellowDiamond.activeSelf &&
            greenDiamond.activeSelf)
        {
            this.diamond.SetActive(true);
            Destroy(this);
        }
    }

}
