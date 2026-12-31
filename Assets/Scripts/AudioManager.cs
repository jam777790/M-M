using UnityEngine;

public enum SfxType
{
    Dead, Hit0, Hit1, LevelUp, Lose, Melee0, Melee1, Range, Select, Win
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM 설정")]
    [SerializeField] private AudioClip bgmClip;
    [Range(0f, 1f)][SerializeField] private float bgmVolume = 0.5f;

    [Header("SFX 클립 연결 (폴더 순서대로)")]
    [SerializeField] private AudioClip deadClip;
    [SerializeField] private AudioClip hit0Clip;
    [SerializeField] private AudioClip hit1Clip;
    [SerializeField] private AudioClip levelUpClip;
    [SerializeField] private AudioClip loseClip;
    [SerializeField] private AudioClip melee0Clip;
    [SerializeField] private AudioClip melee1Clip;
    [SerializeField] private AudioClip rangeClip;
    [SerializeField] private AudioClip selectClip;
    [SerializeField] private AudioClip winClip;

    private AudioSource bgmPlayer;
    private AudioSource sfxPlayer;

    // 보석 연속 습득 피치 연출용 변수
    private float lastGemTime;
    private float currentGemPitch = 1.0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        InitAudioSources();
    }

    private void Start()
    {
        PlayBgm();
    }

    private void InitAudioSources()
    {
        // 1. BGM 전용 플레이어
        GameObject bgmObj = new GameObject("BGM_Player");
        bgmObj.transform.SetParent(transform);
        bgmPlayer = bgmObj.AddComponent<AudioSource>();
        bgmPlayer.clip = bgmClip;
        bgmPlayer.loop = true;
        bgmPlayer.playOnAwake = false;
        bgmPlayer.volume = bgmVolume;

        // 2. SFX 전용 플레이어 (PlayOneShot으로 다중 효과음 동시 재생)
        GameObject sfxObj = new GameObject("SFX_Player");
        sfxObj.transform.SetParent(transform);
        sfxPlayer = sfxObj.AddComponent<AudioSource>();
        sfxPlayer.loop = false;
        sfxPlayer.playOnAwake = false;
    }

    public void PlayBgm()
    {
        if (bgmClip == null) return;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.Play();
    }

    public void StopBgm() => bgmPlayer.Stop();

    // 레벨업 일시정지 시 BGM 볼륨 50% 감쇠 연출
    public void SetBgmPauseDim(bool isPaused)
    {
        bgmPlayer.volume = isPaused ? bgmVolume * 0.5f : bgmVolume;
    }

    // 일반 효과음 재생
    public void PlaySfx(SfxType type)
    {
        AudioClip clip = GetClip(type);
        if (clip == null) return;

        sfxPlayer.pitch = 1.0f;
        sfxPlayer.PlayOneShot(clip);
    }

    // 타격음/근접음 랜덤 변주 (단조로움 방지 실무 팁)
    public void PlayRandomHit() => PlaySfx(Random.value < 0.5f ? SfxType.Hit0 : SfxType.Hit1);
    public void PlayRandomMelee() => PlaySfx(Random.value < 0.5f ? SfxType.Melee0 : SfxType.Melee1);

    // 경험치 보석 연속 습득 시 피치 상승 연출 (0.05초 내 연속 획득 시 +0.05씩 상향)
    public void PlayGemPickup()
    {
        if (selectClip == null) return;

        if (Time.time - lastGemTime <= 0.05f)
            currentGemPitch = Mathf.Min(currentGemPitch + 0.05f, 1.8f); // 과도한 고음 방지 상한선
        else
            currentGemPitch = 1.0f;

        lastGemTime = Time.time;
        sfxPlayer.pitch = currentGemPitch;
        sfxPlayer.PlayOneShot(selectClip, 0.7f);
    }

    private AudioClip GetClip(SfxType type)
    {
        return type switch
        {
            SfxType.Dead => deadClip,
            SfxType.Hit0 => hit0Clip,
            SfxType.Hit1 => hit1Clip,
            SfxType.LevelUp => levelUpClip,
            SfxType.Lose => loseClip,
            SfxType.Melee0 => melee0Clip,
            SfxType.Melee1 => melee1Clip,
            SfxType.Range => rangeClip,
            SfxType.Select => selectClip,
            SfxType.Win => winClip,
            _ => null
        };
    }
}
