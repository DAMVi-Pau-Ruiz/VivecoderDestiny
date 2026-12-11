
using UnityEngine;

[ExecuteAlways]
public class ItemController : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private int alignmentValue = 10;

    [Header("Item Transform")]
    [SerializeField] private Vector3 itemPosition;
    [SerializeField] private Vector3 itemRotation;
    [SerializeField] private Vector3 itemScale = Vector3.one;

    private GameObject previewItem;

    private void OnEnable()
    {
        UpdatePreview();
    }

    private void OnValidate()
    {
        UpdatePreview();
    }

    private void UpdatePreview()
    {
        if (Application.isPlaying)
            return;

        if (previewItem != null)
            DestroyImmediate(previewItem);

        if (itemPrefab == null)
            return;

        previewItem = Instantiate(itemPrefab, transform);

        previewItem.name = "Item Preview";

        previewItem.transform.localPosition = itemPosition;
        previewItem.transform.localRotation = Quaternion.Euler(itemRotation);
        previewItem.transform.localScale = itemScale;
    }

    private void Awake()
    {
        if (!Application.isPlaying)
            return;

        if (itemPrefab == null)
            return;

        GameObject item = Instantiate(itemPrefab, transform);

        item.transform.localPosition = itemPosition;
        item.transform.localRotation = Quaternion.Euler(itemRotation);
        item.transform.localScale = itemScale;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!Application.isPlaying)
            return;

        if (!other.CompareTag("Player"))
            return;

        AlignmentManager.Instance.ModifyAlignment(alignmentValue);

        Destroy(gameObject);
    }
}
