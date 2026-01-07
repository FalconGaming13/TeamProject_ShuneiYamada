using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ゲーム全体のサウンド（BGM・SE）を管理するシングルトンクラス。
/// 音量の保存（PlayerPrefs）、BGMの切り替え、SEの再生／ループ再生など、
/// 共通的なサウンド制御を一括で行う。
/// </summary>
public class SoundManager : MonoBehaviour
{
    // =========================================================
    // シングルトン本体
    // =========================================================
    public static SoundManager Instance;

    [Header("Audio Sources（BGMとSE用）")]
    public AudioSource bgmSource;   // BGM再生用AudioSource
    public AudioSource seSource;    // SE（効果音）再生用AudioSource

    [Header("Audio Clips（音楽データ）")]
    public AudioClip[] bgmClips;    // BGM音源リスト
    public AudioClip[] seClips;     // SE音源リスト

    private float currentSE_volume; // SE音量の現在値（変化検知に使用）

    // =========================================================
    // 初期化処理（シングルトンの確立）
    // =========================================================
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject); // 必要に応じてシーンを跨いで保持可能

            // --- 保存済み音量設定を読み込む（デフォルト0.5） ---
            float savedBGMVol = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
            float savedSEVol = PlayerPrefs.GetFloat("SEVolume", 0.5f);

            // --- AudioSourceに反映 ---
            bgmSource.volume = savedBGMVol;
            seSource.volume = savedSEVol;
            currentSE_volume = savedSEVol;
        }
        else
        {
            Destroy(gameObject); // 重複インスタンスを削除
        }
    }

    // =========================================================
    // BGM関連処理
    // =========================================================

    /// <summary>
    /// 指定インデックスのBGMを再生。
    /// </summary>
    public void PlayBGM(int index)
    {
        if (index < bgmClips.Length)
        {
            bgmSource.clip = bgmClips[index];
            bgmSource.Play();
        }
        else
        {
            Debug.LogWarning("指定されたBGMインデックスが範囲外です: " + index);
        }
    }

    /// <summary>
    /// BGM音量を設定・保存。
    /// </summary>
    public void SetBGMVolume(float volume)
    {
        bgmSource.volume = volume;
        PlayerPrefs.SetFloat("BGMVolume", volume); // 永続保存
    }

    /// <summary>
    /// BGMのミュートON/OFFを切り替え。
    /// </summary>
    public void ToggleBGM(bool isOn)
    {
        bgmSource.mute = !isOn;
    }

    // =========================================================
    // SE（効果音）関連処理
    // =========================================================

    /// <summary>
    /// 一回限りのSEを再生（PlayOneShot）。
    /// </summary>
    public void PlaySE(int index)
    {
        if (index < seClips.Length)
        {
            seSource.clip = seClips[index];
            seSource.PlayOneShot(seSource.clip);
        }
        else
        {
            Debug.LogWarning("指定されたSEインデックスが範囲外です: " + index);
        }
    }

    /// <summary>
    /// 音量変更があった場合のみ再生するSE（設定変更音などに使用）。
    /// </summary>
    public void PlaySE2(int index)
    {
        // 音量が変化していない場合は再生しない
        if (currentSE_volume == seSource.volume) return;

        if (index < seClips.Length)
        {
            seSource.clip = seClips[index];
            seSource.Play();
        }
        currentSE_volume = seSource.volume; // 現在音量を更新
    }

    /// <summary>
    /// SE音量を設定・保存。
    /// </summary>
    public void SetSEVolume(float volume)
    {
        seSource.volume = volume;
        PlayerPrefs.SetFloat("SEVolume", volume);
    }

    /// <summary>
    /// SEのミュートON/OFFを切り替え。
    /// </summary>
    public void ToggleSE(bool isOn)
    {
        seSource.mute = !isOn;
    }

    /// <summary>
    /// 指定したSEをループ再生。
    /// </summary>
    public void PlaySELoop(int index)
    {
        if (index < seClips.Length)
        {
            seSource.clip = seClips[index];
            seSource.loop = true;
            seSource.Play();
        }
    }

    /// <summary>
    /// 現在再生中のSEを停止。
    /// </summary>
    public void StopSE()
    {
        seSource.Stop();
        seSource.loop = false;
    }
}