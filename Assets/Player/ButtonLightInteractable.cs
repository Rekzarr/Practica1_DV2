using System.Collections;
using UnityEngine;

public class ButtonLightInteractable : MonoBehaviour, IInteractable
{

    [SerializeField] private int selection;
    [SerializeField] private Light luzAControlar;
    [SerializeField] private SequenceCheker sequenceCheker;

    private Coroutine corrutine;

    void Start()
    {
        luzAControlar.enabled = false;
        if (selection == null)
        {
            Debug.LogWarning("ERROR Light without selection");
        }
    }


    public void Interact(GameObject playerInteract)
    {
        luzAControlar.enabled = false;

        bool isCorrectSelection = sequenceCheker.Select(selection);
        
        if (!isCorrectSelection) return;

        if (corrutine != null)
        {
            StopCoroutine(corrutine);
        }

        corrutine = StartCoroutine(TurnOn());
    }

    private IEnumerator TurnOn()
    {
        luzAControlar.enabled = true;

        yield return new WaitForSeconds(1.0f);

        luzAControlar.enabled = false;
    }


}
