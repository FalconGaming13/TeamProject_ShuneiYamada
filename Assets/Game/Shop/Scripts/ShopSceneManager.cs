using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopSceneManager : MonoBehaviour
{
    private void Start()
    {
        SoundManager.Instance.PlayBGM(1); // BGMを再生
    }
}
