using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public sound[] musicSounds, sfxSounds;
    public AudioSource musicSource, _musicSource,sfxSource,_sfxSource;

    public void Awake()
    {
        if(Instance==null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            AudioManager.Instance.PlayMusic("bgm");
            AudioManager.Instance.musicSource.loop = true;
        }
        else
        {
            Destroy(gameObject);
            AudioManager.Instance.PlayMusic("bgm");
            AudioManager.Instance.musicSource.loop = true;
        }
    }
    public void PlayMusic(string name)
    {
        sound s = Array.Find(musicSounds, x => x.name == name);
        if(s!=null)
        {
            musicSource.clip = s.clip;
            musicSource.Play();
        }
    }
    public void PlaySfx(string name)
    {
        sound s = Array.Find(sfxSounds, x => x.name == name);
        if(s!=null)
        {
            sfxSource.PlayOneShot(s.clip);
        }

    }
    public bool MusicName(string name)
    {
        sound s = Array.Find(musicSounds, x => x.name == name);

        if (musicSource.clip == s.clip)
        {
            return true;
        }
        else return false;
    }
    public bool SfxName(string name)
    {
        sound s = Array.Find(sfxSounds, x => x.name == name);

        if (sfxSource.clip == s.clip)
        {
            return true;
        }
        else return false;
    }
    public void _PlaySameTimeSfx()
    {
        _sfxSource.Play();
    }
    public void _PlaySameTimeMusic()
    {
        _musicSource.Play();
    }
    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
        
    }
    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
    }
    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }
    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}

