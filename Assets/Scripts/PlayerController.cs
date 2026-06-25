using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  PlayerController ― プレイヤーを動かす（テンプレート）
//  ------------------------------------------------------------
//  ★このスクリプトでできること
//    ・矢印キー（← → ↑ ↓）で前後左右に動く        … 第4回
//    ・スペースキーでジャンプする（AddForce）        … 第4回
//    ・地面にいるときだけ跳べる（isGround フラグ）    … 第10回
//
//  ★使い方
//    1. 動かしたいオブジェクト（Cube や好きなモデル）にこの
//       スクリプトをドラッグしてアタッチする。
//    2. そのオブジェクトに Rigidbody を追加する（Add Component → Rigidbody）。
//    3. Inspector で moveSpeed / jumpPower の数字を好きに変える。
//
//  ★自由に変えてOK
//    ・moveSpeed … 動く速さ
//    ・jumpPower … ジャンプの高さ
// ============================================================

public class PlayerController : MonoBehaviour
{
    // Inspector から変えられる設定（public にすると Inspector に出る）
    public float moveSpeed = 5f;    // 動く速さ
    public float jumpPower = 300f;  // ジャンプの強さ

    private Rigidbody rb;           // 力を加えるための部品
    private bool isGround = true;   // 地面にいるか（true/false のフラグ）

    void Start()
    {
        // このオブジェクトに付いている Rigidbody を取得しておく
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // --- 矢印キーで移動（押している間ずっと動く）---
        if (Input.GetKey(KeyCode.RightArrow)) transform.position += Vector3.right   * moveSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.LeftArrow))  transform.position += Vector3.left    * moveSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.UpArrow))    transform.position += Vector3.forward * moveSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.DownArrow))  transform.position += Vector3.back    * moveSpeed * Time.deltaTime;

        // --- スペースキーでジャンプ（地面にいるときだけ）---
        if (Input.GetKeyDown(KeyCode.Space) && isGround)
        {
            rb.AddForce(Vector3.up * jumpPower);
            isGround = false;   // 跳んだら「地面にいない」状態にする
        }
    }

    // 何か（地面など）にぶつかった瞬間に呼ばれる
    private void OnCollisionEnter(Collision collision)
    {
        // 着地したので、また跳べるように戻す
        isGround = true;
    }
}
