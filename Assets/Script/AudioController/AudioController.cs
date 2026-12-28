using UnityEngine;
//AudioController.Instance.ä÷êî();Ç≈åƒÇ—ÇæÇµ
public class AudioController : MonoBehaviour
{
    public static AudioController Instance { get; private set; }

    // AudioSource
    [SerializeField] private AudioSource seAudioSource;
    [SerializeField] private AudioSource bgmAudioSource;

    // SE
    [SerializeField] private AudioClip jampSE;
    [SerializeField] private AudioClip tyakutiSE;
    [SerializeField] private AudioClip tutorialSE;
    [SerializeField] private AudioClip startSE;
    [SerializeField] private AudioClip upSE;
    [SerializeField] private AudioClip downSE;
    [SerializeField] private AudioClip createSE;
    [SerializeField] private AudioClip warpSE;
    [SerializeField] private AudioClip changeSE;
    [SerializeField] private AudioClip highJumpSE;
    [SerializeField] private AudioClip playSE;
    [SerializeField] private AudioClip pauseSE;
    [SerializeField] private AudioClip moziokuriSE;
    [SerializeField] private AudioClip goalSE;
    [SerializeField] private AudioClip mutekiSE;
    [SerializeField] private AudioClip damageSE;

    // BGM
    [SerializeField] private AudioClip BGM1;
    [SerializeField] private AudioClip BGM2;
    [SerializeField] private AudioClip BGM3;
    [SerializeField] private AudioClip BGM4;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // SE
    public void JampSE()
    {
        seAudioSource.PlayOneShot(jampSE);
    }

    public void TyakutiSE()
    {
        seAudioSource.PlayOneShot(tyakutiSE);
    }

    public void TutorialSE()
    {
        seAudioSource.PlayOneShot(tutorialSE);
    }

    public void StartSE()
    {
        seAudioSource.PlayOneShot(startSE);
    }

    public void UpSE()
    {
        seAudioSource.PlayOneShot(upSE);
    }

    public void DownSE()
    {
        seAudioSource.PlayOneShot(downSE);
    }

    public void CreateSE()
    {
        seAudioSource.PlayOneShot(createSE);
    }

    public void WarpSE()
    {
        seAudioSource.PlayOneShot(warpSE);
    }

    public void ChangeSE()
    {
        seAudioSource.PlayOneShot(changeSE);
    }

    public void HighJumpSE()
    {
        seAudioSource.PlayOneShot(highJumpSE);
    }

    public void PlaySE()
    {
        seAudioSource.PlayOneShot(playSE);
    }

    public void PauseSE()
    {
        seAudioSource.PlayOneShot(pauseSE);
    }

    public void MoziokuriSE()
    {
        seAudioSource.PlayOneShot(moziokuriSE);
    }

    public void GoalSE()
    {
        seAudioSource.PlayOneShot(goalSE);
    }

    public void MutekiSE()
    {
        seAudioSource.PlayOneShot(mutekiSE);
    }

    public void DamageSE()
    {
        seAudioSource.PlayOneShot(damageSE);
    }

    // BGM
    public void PlayBGM1()
    {
        PlayBGM(BGM1);
    }

    public void PlayBGM2()
    {
        PlayBGM(BGM2);
    }

    public void PlayBGM3()
    {
        PlayBGM(BGM3);
    }

    public void PlayBGM4()
    {
        PlayBGM(BGM4);
    }

    private void PlayBGM(AudioClip bgm)
    {
        bgmAudioSource.clip = bgm;
        bgmAudioSource.Play();
    }

    public void StopBGM()
    {
        bgmAudioSource.Stop();
    }
}


