
using UnityEngine;

public class AlignmentManager : MonoBehaviour
{
    public static AlignmentManager Instance { get; private set; }

    [Header("Alignment")]
    [SerializeField] private int alignmentScore = 0;

    private const int MinAlignment = -100;
    private const int MaxAlignment = 100;

    public int AlignmentScore => alignmentScore;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ModifyAlignment(int amount)
    {
        alignmentScore += amount;

        alignmentScore = Mathf.Clamp(
            alignmentScore,
            MinAlignment,
            MaxAlignment
        );

        Debug.Log("Alignment: " + alignmentScore);
    }

    public void ResetAlignment()
    {
        alignmentScore = 0;
    }
}
