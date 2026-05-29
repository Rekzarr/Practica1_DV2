using UnityEngine;

public class SequenceCheker : MonoBehaviour
{
    [SerializeField] int currentI;
    [SerializeField] LightsSequence lightsSequence;
    [SerializeField] bool finishSequence;

    void Start()
    {
        finishSequence = false;
        currentI = 0;
    }

    public bool Select(int selection)
    {
        if (finishSequence) return false;

        bool correctSequence = lightsSequence.IsISelectionGood(currentI, selection);
        if (!correctSequence)
        {
            currentI = 0;
            return false;
        }

        // finall all
        if (lightsSequence.IsILastSelection(currentI))
        {
            finishSequence = true;
        }
        else
            currentI = currentI + 1;
        
        return true;
    }
}
