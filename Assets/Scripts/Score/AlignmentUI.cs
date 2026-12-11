
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AlignmentUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider alignmentSlider;
    [SerializeField] private TMP_Text rankText;

    [Header("Colors")]
    [SerializeField] private Color programmerColor = new Color(0.2f, 0.55f, 1f);
    [SerializeField] private Color vivecoderColor = new Color(0.9f, 0.3f, 0.25f);
    [SerializeField] private Color neutralColor = Color.gray;

    private Image fillImage;

    private void Start()
    {
        fillImage = alignmentSlider.fillRect.GetComponent<Image>();
        UpdateUI();
    }

    private void Update()
    {
        if (AlignmentManager.Instance == null)
            return;

        UpdateUI();
    }

    private void UpdateUI()
    {
        int score = AlignmentManager.Instance.AlignmentScore;

        // La barra siempre muestra la intensidad de la afinidad.
        alignmentSlider.value = Mathf.Abs(score);

        if (score > 0)
        {
            fillImage.color = programmerColor;
            UpdateRank(score, "Programmer");
        }
        else if (score < 0)
        {
            fillImage.color = vivecoderColor;
            UpdateRank(Mathf.Abs(score), "Vivecoder");
        }
        else
        {
            fillImage.color = neutralColor;
            rankText.text = "Neutral";
        }
    }


    private void UpdateRank(int score, string faction)
    {
        if (score <= 10)
            rankText.text = faction + " Rookie";
        else if (score <= 20)
            rankText.text = faction + " Junior";
        else if (score <= 30)
            rankText.text = faction + " Skilled";
        else if (score <= 40)
            rankText.text = faction + " Advanced";
        else if (score <= 50)
            rankText.text = faction + " Professional";
        else if (score <= 60)
            rankText.text = faction + " Elite";
        else if (score <= 70)
            rankText.text = faction + " Expert";
        else if (score <= 80)
            rankText.text = faction + " Master";
        else if (score <= 90)
            rankText.text = faction + " Legendary";
        else
            rankText.text = faction + " Mythic";
    }

}
