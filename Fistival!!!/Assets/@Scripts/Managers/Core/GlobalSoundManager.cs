using UnityEngine;
using Defines;
using System.Collections.Generic;

namespace Manager.Core
{
    public class GlobalSoundManager
    {
        private Dictionary<string,AudioClip> _cachedSounds = new Dictionary<string,AudioClip>(32);
        private AudioSource[] _channels = null;
        private GameObject _soundRoot = null;

        public void Init()
        {
            if (_soundRoot == null)
            {
                _soundRoot = GameObject.Find("@GlobalSoundRoot");
                if (_soundRoot == null)
                {
                    _soundRoot = new GameObject { name = "@GlobalSoundRoot" };
                    Object.DontDestroyOnLoad(_soundRoot);

                    string[] soundTypeNames = System.Enum.GetNames(typeof(SoundChannel));
                    int channelCnt = (int)SoundChannelInfo.CHANNEL_CNT;
                    _channels = new AudioSource[channelCnt];
                    for(int i = 0; i < channelCnt; i++)
                    {
                        GameObject go = new GameObject(soundTypeNames[i]);
                        go.transform.parent = _soundRoot.transform;
                        _channels[i] = go.AddComponent<AudioSource>();
                    }
                }
            }
            AudioListener.pause = false;
        }

        /// <param name="channel"></param>
        /// <param name="key"></param>
        /// <param name="loop"></param>
        /// <param name="pitch"></param>
        public void Play(SoundChannel channel, string key, bool loop, float pitch = 1.0f)
        {
            AudioSource audioSource = GetSource(channel);

            if(audioSource == null)
            {
                return;
            }


            AudioClip clip = LoadAudioClip(key);

            if (clip == null)
            {
                return;
            }

            audioSource.pitch = pitch;
            if (channel < SoundChannel.EFFECT_0)
            {
                audioSource.Stop();
                audioSource.loop = loop;
                audioSource.clip = clip;
                audioSource.Play();
                _channels[(int)channel] = audioSource;
            }
            else
            {
                audioSource.PlayOneShot(clip);
            }
        }

        public void Pause(SoundChannel channel)
        {
            var source = GetSource(channel);
            if(source == null || source.isPlaying == false)
            {
                return;
            }
            source.Pause();
        }

        public void SetChannelVolumAt(SoundChannelType type, float volume)
        {
            switch(type)
            {
                case SoundChannelType.BGM:
                    GetSource(SoundChannel.BGM_0).volume = volume;
                    GetSource(SoundChannel.BGM_1).volume = volume;
                    break;
                case SoundChannelType.SUB_BGM:
                    GetSource(SoundChannel.SUB_BGM_0).volume = volume;
                    GetSource(SoundChannel.SUB_BGM_1).volume = volume;
                    break;
                case SoundChannelType.EFFECT:
                    GetSource(SoundChannel.EFFECT_0).volume = volume;
                    GetSource(SoundChannel.EFFECT_1).volume = volume;
                    break;
            }
        }

        public void UnPause(SoundChannel channel)
        {
            var source = GetSource(channel);
            if (source == null || source.isPlaying)
            {
                return;
            }

            source.UnPause();
        }

        public void PauseAll()
        {
            foreach(int a in System.Enum.GetValues(typeof(SoundChannel)))
            {
                if(a<0)
                {
                    return;
                }
                Pause((SoundChannel)a);
            }
            AudioListener.pause = true;
        }

        public void UnPauseAll()
        {
            AudioListener.pause = false;
            foreach (int a in System.Enum.GetValues(typeof(SoundChannel)))
            {
                if (a < 0)
                {
                    return;
                }
                UnPause((SoundChannel)a);
            }
        }

        public bool IsPlaying(SoundChannel channel)
        {
            return GetSource(channel).isPlaying;
        }

        public float GetSoundTime(SoundChannel channel)
        {
            return GetSource(channel).time;
        }

        
        private AudioSource GetSource(SoundChannel channel)
        {
            if (channel < SoundChannel.BGM_0 || (int)channel >= (int)SoundChannelInfo.CHANNEL_CNT)
            {
#if UNITY_EDITOR
                Debug.LogWarning("wrong channel number");
#endif  
                return null;
            }
            return _channels[(int)channel];
        }


        public void PlayBGMInIdleChannel(SoundChannelType type, string key, bool loop, float pitch = 1.0f)
        {
            SoundChannel channel = SoundChannel.UNKNOWN;
            int channelIdxStart = (int)type;
            int channelCnt = GetChannelCnt(type);

            for (int i = channelIdxStart, end = channelIdxStart + channelCnt; i < end; i++)
            {
                if (_channels[i].isPlaying == false)
                {
                    channel = (SoundChannel)i;
                }
            }

            Play(channel, key, loop, pitch);
        }

        public void StopAt(SoundChannel channel)
        {
            var source = GetSource(channel);

            if(source == null)
            {
                return;
            }

            source.Stop();
        }

        public void StopAll()
        {
            foreach (var source in _channels)
            {
                if(source.source != null)
                {
                    source.source.Stop();
                }
            }
        }

        public void StopAllOf(SoundChannelType type)
        {
            int channelIdxStart = (int)type;
            int channelCnt = GetChannelCnt(type);

            for(int i=channelIdxStart, end=channelIdxStart+channelCnt; i < end;i++)
            {
                _channels[i].Stop();
            }
        }

        public void Clear()
        {
            StopAll();
            _cachedSounds.Clear();
            AudioListener.pause = false;
        }


        private AudioClip LoadAudioClip(string audioClipName)
        {
            AudioClip clip;
            if (_cachedSounds.TryGetValue(audioClipName, out clip))
            {
                return clip;
            }

            clip = Managers.Instance.ResourceManager.Load<AudioClip>(audioClipName);
            if (clip == null)
            {
                _cachedSounds.Add(audioClipName, clip);
            }
            return clip;
        }

        public int GetChannelCnt(SoundChannelType type)
        {
            switch (type)
            {
                case SoundChannelType.BGM:
                    return (int)SoundChannelInfo.BGM_CHANNEL_CNT;
                case SoundChannelType.SUB_BGM:
                    return (int)SoundChannelInfo.SUB_BGM_CHANNEL_CNT;
                case SoundChannelType.EFFECT:
                    return (int)SoundChannelInfo.EFFECT_CHANNEL_CNT;
            }
            return -1;
        }
    }
}