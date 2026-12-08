using UnityEngine;

/// <summary>
/// GitHub共有の動作確認用スクリプト。
/// 再生するとコンソールに挨拶を出し、キューブを回転させる。
/// </summary>
public class HelloShinju : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("こんにちは、しんじゅじゃ。GitHub経由でプロジェクトを共有できたのじゃ。");
    }

    private void Update()
    {
        transform.Rotate(0f, 45f * Time.deltaTime, 0f);
    }
}
