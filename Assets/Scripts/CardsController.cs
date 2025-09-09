using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CardController : MonoBehaviour
{
    [Header("Card Settings")]
    [SerializeField] Card CardPrefab;
    [SerializeField] Transform CardGridTransform;
    [SerializeField] Sprite[] sprites;

    [Header("UI References")]
    [SerializeField] UnityEngine.UI.Text scoreText;
    [SerializeField] UnityEngine.UI.Text comboText;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] UnityEngine.UI.Text finalScoreText;

    [Header("Audio Clips")]
    [SerializeField] AudioClip flipClip;
    [SerializeField] AudioClip matchClip;
    [SerializeField] AudioClip mismatchClip;
    [SerializeField] AudioClip gameOverClip;

    private AudioSource audioSource;

    private List<Sprite> spritePairs;
    private List<Card> allCards = new List<Card>();

    private Card firstSelectedCard;
    private Card secondSelectedCard;

    private int score = 0;
    private int combo = 0;

    private void Awake()
    {
        // create a temporary AudioSource if one doesn’t exist
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        PrepareSprites();
        CreateCards();
        UpdateUI();
    }

    private void PrepareSprites()
    {
        spritePairs = new List<Sprite>();
        for (int i = 0; i < sprites.Length; i++)
        {
            spritePairs.Add(sprites[i]);
            spritePairs.Add(sprites[i]);
        }

        ShuffleSprites(spritePairs);
    }

    private void CreateCards()
    {
        for (int i = 0; i < spritePairs.Count; i++)
        {
            Card card = Instantiate(CardPrefab, CardGridTransform);
            card.SetIconSprite(spritePairs[i]);
            card.Controller = this;
            allCards.Add(card);
        }
    }

    public void SetSelected(Card card)
    {
        if (!card.IsSelected)
        {
            card.Show();
            PlaySfx(flipClip);

            if (firstSelectedCard == null)
            {
                firstSelectedCard = card;
                return;
            }

            if (secondSelectedCard == null)
            {
                secondSelectedCard = card;
                StartCoroutine(CheckMatch(firstSelectedCard, secondSelectedCard));
                firstSelectedCard = null;
                secondSelectedCard = null;
            }
        }
    }

    private IEnumerator CheckMatch(Card a, Card b)
    {
        yield return new WaitForSeconds(0.3f);

        if (a.IconSprite == b.IconSprite)
        {
            score += 100 + (combo * 20);
            combo++;
            PlaySfx(matchClip);
        }
        else
        {
            a.Hide();
            b.Hide();
            combo = 0;
            PlaySfx(mismatchClip);
        }

        UpdateUI();
        CheckGameOver();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (comboText != null)
            comboText.text = $"Combo: {combo}";
    }

    private void CheckGameOver()
    {
        foreach (var card in allCards)
        {
            if (!card.IsSelected)
                return; // still unmatched cards
        }

        PlaySfx(gameOverClip);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = $"Final Score: {score}";
        }

        UnityEngine.Debug.Log($"🎉 Game Over! Final Score: {score}");
    }

    private void ShuffleSprites(List<Sprite> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);
            Sprite temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
