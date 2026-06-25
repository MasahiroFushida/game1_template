using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  ItemSpawner ― アイテムをランダムな場所に次々と発生させる（テンプレート）
//  ------------------------------------------------------------
//  ★このスクリプトでできること
//    ・一定の時間ごとに（interval 秒ごとに）                 … 第8回
//    ・決めた範囲の中のランダムな場所に                      … Random.Range
//    ・アイテムの Prefab を1つ生み出す（Instantiate）         … 第5回
//
//  ★使い方
//    1. Hierarchy で空の GameObject（名前は「ItemSpawner」など）を作り、
//       このスクリプトをアタッチする。
//    2. Project の Item.prefab を、Inspector の「Item Prefab」欄にドラッグする。
//    3. 「Sounds」欄に好きな音ファイルを何個か入れる。
//       → アイテムが出るたびに、その中から1つランダムで鳴ります（ドレミなど）。
//    4. interval（発生の間かく）や range（発生する範囲）を好きに変える。
//    5. ▶ で実行すると、ランダムな場所・ランダムな音でアイテムが出てくる。
//
//  ★自由に変えてOK
//    ・sounds … 鳴らす音の候補（ドレミソラなど。増やすほど音のバリエーションUP）
//    ・interval … 何秒ごとに出すか（小さいほどたくさん出る）
//    ・rangeX / rangeZ … 出てくる横・奥行きの広さ
//    ・spawnHeight … 出てくる高さ
// ============================================================

public class ItemSpawner : MonoBehaviour
{
    public GameObject itemPrefab;   // 発生させたいアイテムの Prefab
    public AudioClip[] sounds;      // 鳴らす音の候補（この中から1つランダムで選ぶ）
    public float interval = 1.5f;   // 何秒ごとに出すか
    public float rangeX = 4f;       // 左右に出る広さ（±rangeX）
    public float rangeZ = 4f;       // 奥に出る広さ（0〜rangeZ）
    public float spawnHeight = 1f;  // 出てくる高さ

    private float timer = 0f;       // 時間をためておく箱

    void Update()
    {
        // 毎フレーム、経過した時間を足していく
        timer += Time.deltaTime;

        // ためた時間が interval（間かく）を超えたら、1個出す
        if (timer >= interval)
        {
            timer = 0f;   // タイマーをリセット

            // ランダムな場所を決める（x は左右、z は奥行き）
            float x = Random.Range(-rangeX, rangeX);
            float z = Random.Range(0f, rangeZ);
            Vector3 pos = new Vector3(x, spawnHeight, z);

            // その場所にアイテムを生み出す
            if (itemPrefab != null)
            {
                GameObject item = Instantiate(itemPrefab, pos, Quaternion.identity);

                // 出てきたアイテムに、候補の中からランダムな音をはめる
                if (sounds != null && sounds.Length > 0)
                {
                    AudioSource a = item.GetComponent<AudioSource>();
                    if (a != null)
                    {
                        a.clip = sounds[Random.Range(0, sounds.Length)];
                    }
                }
            }
        }
    }
}
