using GamePackages.Core.Validation;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Events;

namespace GamePackages.Audio
{
    public class AppSounds : MonoBehaviour
    {
        public static float MusicVolume
        {
            set
            {
                instScene.data.MusicVolume = value;
                VolumeChanged?.Invoke();// Call MixerGroup
            }
        }

        public static float SoundsVolume
        {
            set
            {
                instScene.data.SoundVolume = value;
                VolumeChanged?.Invoke();// Call MixerGroup
            }
        }

        public static event UnityAction VolumeChanged;


        [SerializeField, IsntNull] AppSoundsSettings appSoundsSettings;
        [SerializeField, IsntNull] SoundSetPlayer soundPlayerPrefab;

        static AppSounds instScene;
        static AppSounds instDontDestroyOnLoad;
        AppAudioAccountData data;


        public static void SetAsSceneSound(AppSounds appSounds)
        {
            instScene = appSounds;
        }

        public static void SetAsDontDestroyOnLoadAppSounds(AppSounds appSounds)
        {
            instDontDestroyOnLoad = appSounds;
        }

        public void Init(AppAudioAccountData data)
        {
            Assert.IsNotNull(data);

            this.data = data;
            // pool = new Pool<SoundSetPlayer>(transform, soundPlayerPrefab);
            // pool.FillPool(32);
        }

        public static SoundSetPlayer GetSoundPlayer(SoundsSet soundsSet)
        {
            var inst = soundsSet.dontDestroyOnload ? instDontDestroyOnLoad : instScene;
            return inst.GetSoundPlayerInternal(soundsSet);
        }

        SoundSetPlayer GetSoundPlayerInternal(SoundsSet soundsSet)
        {
            if (!soundsSet.soundSetPlayer)
            {
                soundsSet.soundSetPlayer = Instantiate(soundPlayerPrefab, transform);
                soundsSet.soundSetPlayer.SetSoundSet(soundsSet);
            }

            return soundsSet.soundSetPlayer;
        }

        public static void Play(SoundsSet soundSet)
        {
            GetSoundPlayer(soundSet).Play();
        }
    }
}