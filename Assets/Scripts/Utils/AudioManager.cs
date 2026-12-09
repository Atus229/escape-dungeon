using UnityEngine;
namespace EscapeDungeon.Utils
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Player")]
        public AudioClip footstepClip;

        [Header("Round")]
        public AudioClip winRoundClip;
        public AudioClip loseRoundClip;

        [Header("Item")]
        public AudioClip itemPickupClip;

        [Header("Enemy")]
        public AudioClip enemyWalkClip;
        public AudioClip enemyAttackClip;

        private AudioSource _audioSource;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.playOnAwake = false;
        }

        public void PlayOneShot(AudioClip clip, float volume = 0.2f)
        {
            if (clip == null) return;
            _audioSource.PlayOneShot(clip, volume);
        }
    }
}
