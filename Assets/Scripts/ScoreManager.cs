using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;   // ← UI（Text）を使うときに必要 … 第6回

// ============================================================
//  ScoreManager ― スコアを数えて画面に表示する（テンプレート）
//  ------------------------------------------------------------
//  ★このスクリプトでできること
//    ・スコアを覚えておく                              … 第6回
//    ・画面の Text にスコアを表示する                   … 第6回
//    ・他のスクリプトから AddScore() でスコアを足せる
//
//  ★使い方
//    1. Hierarchy で空の GameObject（名前は「ScoreManager」など）を作り、
//       このスクリプトをアタッチする。
//    2. UI → Text - Legacy で Text を1つ置く。
//    3. その Text を Inspector の「Score Text」欄にドラッグして紐づける。
//    4. アイテム側（SoundItem.cs）から自動でスコアが足されます。
//
//  ★メモ
//    music：得点の代わりに「鳴らした音の数」を数える、などに変えてもOK。
// ============================================================

public class ScoreManager : MonoBehaviour
{
    public Text scoreText;   // スコアを表示する Text（Inspector でセット）
    private int score = 0;   // 今のスコア

    void Start()
    {
        // 最初の表示を更新しておく
        UpdateText();
    }

    // 他のスクリプトから「点を足して！」と呼ぶための入口
    // 例：ScoreManager から見つけて  manager.AddScore(1);
    public void AddScore(int amount)
    {
        score += amount;   // スコアを増やす
        UpdateText();      // 画面の表示を更新する
    }

    // Text の文字を今のスコアに書きかえる
    private void UpdateText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
