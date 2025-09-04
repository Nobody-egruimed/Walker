using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    //プレイヤーのHPを管理する変数(容易に触れられないようにprivateな変数にする)
    private int PlayerHitPoint = 3;

    //プレイヤーのHPを減らす処理
    //プレイヤーのHPを表示させる処理
    public GameObject PlayerHPUI;

     //プレイヤーのHPを減らす処理
     void PlayerHitPointDown()
     {
        //↓PlayerHitPoint = PlayerHitPoint -1の処理を省略した書き方
        PlayerHitPoint--;
        Debug.Log(PlayerHitPoint);
     }
}
