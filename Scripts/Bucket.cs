using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Bucket : MonoBehaviour
{
    public int Score = 0;
    public int Lives = 3;

    public Transform heartPanel;
    private List<GameObject> hearts = new List<GameObject>();

    public bool hasShield = false;
    public GameObject shieldVisual;

    public AudioClip fruitSound;
    public AudioClip rottenSound;
    public AudioClip bombHitSound;
    public AudioClip shieldPickupSound;
    public AudioClip shieldBreakSound;
    private AudioSource audioSource;

    public LevelManager levelManager;

    public Color goodColor = Color.green;
    public Color badColor = Color.red;
    public Color shieldColor = Color.cyan;
    private ParticleSystem catchEffect;

    void Start()
    {
        hearts.Clear();
        for (int i = heartPanel.childCount - 1; i >= 0; i--)
        {
            hearts.Add(heartPanel.GetChild(i).gameObject);
        }
        Lives = hearts.Count;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);

        audioSource = GetComponent<AudioSource>();
        catchEffect = GetComponentInChildren<ParticleSystem>();

        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Fruit"))
        {
            PlayEffect(goodColor);
            if (fruitSound != null)
                audioSource.PlayOneShot(fruitSound);

            Score++;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Banana"))
        {
            PlayEffect(goodColor);
            if (fruitSound != null)
                audioSource.PlayOneShot(fruitSound);

            Score += 3;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("RottenFruit"))
        {
            PlayEffect(badColor);
            if (rottenSound != null)
                audioSource.PlayOneShot(rottenSound);

            Score--;
            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Bomb"))
        {
            if (hasShield)
            {
                hasShield = false;
                PlayEffect(shieldColor);
                if (shieldVisual != null)
                    shieldVisual.SetActive(false);

                if (shieldBreakSound != null)
                    audioSource.PlayOneShot(shieldBreakSound);
            }
            else
            {
                if (bombHitSound != null)
                    audioSource.PlayOneShot(bombHitSound);

                PlayEffect(badColor);
                LoseLife();
            }

            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.CompareTag("Shield"))
        {
            PlayEffect(shieldColor);
            if (shieldPickupSound != null)
                audioSource.PlayOneShot(shieldPickupSound);

            ActivateShield();
            Destroy(collision.gameObject);
        }
    }

    private void PlayEffect(Color color)
    {
        var main = catchEffect.main;
        main.startColor = color;
        catchEffect.Play();
    }

    public void LoseLife()
    {
        Lives--;
        Debug.Log("Izgubio si život. Preostalo: " + Lives);

        int indexToHide = hearts.Count - 1 - Lives;
        if (indexToHide >= 0 && indexToHide < hearts.Count)
        {
            Image heartImage = hearts[indexToHide].GetComponent<Image>();
            if (heartImage != null)
            {
                Color c = heartImage.color;
                c.a = 0f;
                heartImage.color = c;
            }
        }

        if (Lives <= 0)
        {
            Debug.Log("Game Over!");
            if (levelManager != null)
                levelManager.ShowLevelFailedPanel();
            else
                SceneManager.LoadScene(1);
        }
    }

    public void ActivateShield()
    {
        hasShield = true;
        if (shieldVisual != null)
            shieldVisual.SetActive(true);
    }
}
