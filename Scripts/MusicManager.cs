using UnityEngine;


public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    public AudioClip AppleSlice;
    public AudioClip BananaSlice;
    public AudioClip sliceSound;
    public AudioClip CoconutSlice;
    public AudioClip berrySlice;
    private AudioSource audioSource;

    public AudioClip missSound;
    public AudioClip gameOverSound;
    public AudioClip buttonClickSound;
    void Awake()
    {
        Debug.Log("MusicManager created: " + instance);

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // keep music across scenes
        }
        else
        {
            Destroy(gameObject); // avoid duplicates
        }

        audioSource = GetComponent<AudioSource>();
        if(audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }
    public void PlayFruitSound(string fruitName)
    {
        switch(fruitName)
        {
            case "Apple":
                audioSource.PlayOneShot(AppleSlice);
                break;
            case "Banana":
                audioSource.PlayOneShot(BananaSlice);
                break;
            case "Watermelon":
                audioSource.PlayOneShot(sliceSound);
                break;
            case "Orange":
                audioSource.PlayOneShot(CoconutSlice);
                break;
            case "Pineapple":
                audioSource.PlayOneShot(berrySlice);
                break;
        }
    }

    public void PlaySound(string soundName)
    {
        switch(soundName)
        {
            case "Miss":
                audioSource.PlayOneShot(missSound);
                break;
            case "GameOver":
                audioSource.PlayOneShot(gameOverSound);
                break;
            case "ButtonClick":
                audioSource.PlayOneShot(buttonClickSound);
                break;
        }
    }

}
