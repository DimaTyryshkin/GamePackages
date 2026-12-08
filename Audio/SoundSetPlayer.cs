using GamePackages.Core.Validation;
using UnityEngine;
using UnityEngine.Assertions;

namespace GamePackages.Audio
{
    public class SoundSetPlayer : MonoBehaviour
    {
        [SerializeField, IsntNull] AudioSource audioSource;

        SoundsSet soundsSet;
        AudioClipWrapper audioClipWrapper;
        float localVolume;

        public void SetSoundSet(SoundsSet soundsSet)
        {
            Assert.IsNotNull(soundsSet.AudioMixerGroup);

            this.soundsSet = soundsSet;

#if UNITY_EDITOR
            gameObject.name = "SoundSetPlayer-" + soundsSet.name;
#endif

            localVolume = 1;
            audioClipWrapper = null;
            audioSource.loop = false;
            audioSource.spatialBlend = 0;
            audioSource.outputAudioMixerGroup = soundsSet.AudioMixerGroup;
        }

        //public void SetFollowTarget(Transform target)
        //{ 
        //    audioSource.spatialBlend = 1;
        //    followTarget = target;
        //}

        public void SetWorldPosition(Vector3 position)
        {
            audioSource.spatialBlend = 1;
            transform.position = position;
        }

        public void SetLocalVolume(float localVolume)
        {
            this.localVolume = localVolume;
            audioSource.volume = audioClipWrapper.Volume * this.localVolume;
        }

        public void SetLoop()
        {
            audioSource.loop = true;
        }

        public void Play()
        {
            audioClipWrapper = soundsSet.NextClip();
            audioSource.clip = audioClipWrapper.AudioClip;
            audioSource.pitch = audioClipWrapper.PitchRandom;
            audioSource.time = audioClipWrapper.startTime;
            SetLocalVolume(localVolume);
            audioSource.Play();
        }

        public void Stop()
        {
            audioSource.Stop();
        }
    }
}