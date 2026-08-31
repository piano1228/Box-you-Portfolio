using UnityEngine;

public class AudioController : MonoBehaviour
{
    public static AudioController Instance { get; private set; }
    //AudioController.Instance.ä÷êî();Ç≈åƒÇ—ÇæÇµ

    [SerializeField] private AudioSource audiosource;
    [SerializeField] private AudioClip jamp;
    [SerializeField] private AudioClip damage;
    [SerializeField] private AudioClip clear;
    [SerializeField] private AudioClip bgm;
    [SerializeField] private AudioClip seni;
    [SerializeField] private AudioClip buttomSE;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Playjamp()
    {
        audiosource.PlayOneShot(jamp);

    }

    public void PlayDamage()
    {
        audiosource.PlayOneShot(damage);
    }

    public void PlayClear()
    {
        audiosource.PlayOneShot(clear);
    }

    public void PlayBGM()
    {
        audiosource.PlayOneShot (bgm);
    }

    public void PlaySeni()
    {
        audiosource.PlayOneShot(seni);
    }

    public void PlayButtomSE()
    {
        audiosource.PlayOneShot(buttomSE);
    }
}


