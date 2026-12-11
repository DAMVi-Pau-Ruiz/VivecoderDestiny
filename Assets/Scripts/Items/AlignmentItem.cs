
using UnityEngine;

public class AlignmentItem : MonoBehaviour
{
    [Header("Alignment")]
    [SerializeField] private int alignmentValue = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        AlignmentManager.Instance.ModifyAlignment(alignmentValue);

        Debug.Log("Añadido: " + alignmentValue);

        Destroy(gameObject);
    }
}
