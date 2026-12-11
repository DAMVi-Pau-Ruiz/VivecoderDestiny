
using UnityEngine;

public class AlignmentDoor : MonoBehaviour
{
    [Header("Alignment")]
    [SerializeField] private int alignmentValue = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        AlignmentManager.Instance.ModifyAlignment(alignmentValue);
    }
}
