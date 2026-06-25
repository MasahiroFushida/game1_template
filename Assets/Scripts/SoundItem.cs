using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  SoundItem ― ぶつかると「音が鳴る」アイテム（テンプレート）
//  ------------------------------------------------------------
//  ★このスクリプトでできること（今日の学びの集大成）
//    ・プレイヤーが当たったら効果音を鳴らす          … 第7回・第8回
//    ・パーティクル（キラキラ等）を出す（あれば）     … 第10回
//    ・スコアを1つ増やす                            … 第6回
//    ・自分を消す（取った感じ）                       … 第5回・第7回
//
//  ★使い方
//    1. アイテムにしたいオブジェクト（Capsule など）にこのスクリプトを付ける。
//    2. そのオブジェクトの Collider（Capsule Collider など）の
//       「Is Trigger」に必ずチェックを入れる（★これが無いと音が鳴りません）。
//    3. そのオブジェクトに AudioSource を追加し、AudioClip に効果音を入れる。
//       （Play On Awake は OFF にしておく）
//    4. 鳴らすだけでなく光らせたいときは、子に Particle System を付けて
//       Inspector の「Effect」欄にドラッグする（任意）。
//    5. プレイヤー側には Rigidbody が必要（PlayerController が付いていればOK）。
//
//  ★なぜ Is Trigger？
//    プレイヤーを transform で動かすタイプだと、ふつうの「ぶつかる判定」
//    （OnCollisionEnter）は反応しないことがあります。
//    アイテム取得は「すり抜けながら反応する」トリガー判定が確実です。
//
//  ★音が主役！
//    アイテムごとに違う効果音を入れて、ドレミや和音にすると
//    「動くと音楽になる」作品になります。いろいろ試してみよう。
// ============================================================

public class SoundItem : MonoBehaviour
{
    public ParticleSystem effect;   // 出したいパーティクル（任意。なくてもOK）
    public int point = 1;           // このアイテムで増える点数

    private AudioSource sound;      // 効果音を鳴らす部品

    void Start()
    {
        // このオブジェクトに付いている AudioSource を取得しておく
        sound = GetComponent<AudioSource>();
    }

    // プレイヤーがこのアイテム（トリガー）に入った瞬間に呼ばれる
    private void OnTriggerEnter(Collider other)
    {
        // 入ってきた相手が「Player」タグのときだけ反応する
        if (other.CompareTag("Player"))
        {
            // ① 効果音を鳴らす
            if (sound != null) sound.Play();

            // ② パーティクルがあれば出す
            if (effect != null) effect.Play();

            // ③ スコアを増やす（ScoreManager を探して点を足す）
            ScoreManager manager = FindObjectOfType<ScoreManager>();
            if (manager != null) manager.AddScore(point);

            // ④ 見た目を消して、もう当たらないようにする
            //    （音とエフェクトが出きってから本体を消すために、少し待ってから Destroy）
            if (GetComponent<Renderer>() != null) GetComponent<Renderer>().enabled = false;
            if (GetComponent<Collider>() != null) GetComponent<Collider>().enabled = false;
            Destroy(gameObject, 2f);   // 2秒後にこのアイテムを消す（音・エフェクトの余韻）
        }
    }
}
