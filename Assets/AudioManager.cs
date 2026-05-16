using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public AudioSource bgmAudioSource;  // BGMのAudioSource
    public AudioSource seAudioSource;   // SEのAudioSource
    public Slider bgmSlider;            // BGM用のスライダー
    public Slider seSlider;             // SE用のスライダー

    // プレイヤーの設定から音量を取得するためのキー
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SE_VOLUME_KEY = "SEVolume";

    void Start()
    {
        // PlayerPrefsに保存された音量設定を読み込む
        float savedBGMVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f);  // デフォルトは1（最大音量）
        float savedSEVolume = PlayerPrefs.GetFloat(SE_VOLUME_KEY, 1f);    // デフォルトは1（最大音量）

        // AudioSourceの音量を設定
        bgmAudioSource.volume = savedBGMVolume;
        seAudioSource.volume = savedSEVolume;

        // スライダーの初期値をAudioSourceの音量に合わせる
        bgmSlider.value = savedBGMVolume;
        seSlider.value = savedSEVolume;

        // スライダーの値が変化したときのイベントを設定
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        seSlider.onValueChanged.AddListener(OnSEVolumeChanged);
    }

    // BGMの音量を変更する関数
    void OnBGMVolumeChanged(float value)
    {
        bgmAudioSource.volume = value;
        // 音量設定をPlayerPrefsに保存
        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, value);
        PlayerPrefs.Save();  // 保存を反映
    }

    // SEの音量を変更する関数
    void OnSEVolumeChanged(float value)
    {
        seAudioSource.volume = value;
        // 音量設定をPlayerPrefsに保存
        PlayerPrefs.SetFloat(SE_VOLUME_KEY, value);
        PlayerPrefs.Save();  // 保存を反映
    }
}

