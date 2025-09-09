using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateScore(int score, int combo)
    {
        scoreText.text = $"Score: {score}";
        comboText.text = $"Combo: {combo}";
    }
}
