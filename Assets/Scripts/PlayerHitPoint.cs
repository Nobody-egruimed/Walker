using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHPScript : MonoBehaviour
{
    //プレイヤーのHPを管理する変数(容易に触れられないようにprivateな変数にする)
    [SerializeField]
    private int PlayerHitPoint = 3;

    //プレイヤーのHPを減らす処理
    //プレイヤーのHPを表示させる処理
    public List<GameObject> PlayerHPUI;
    //プレイヤーが敵キャラクターに当たったときの処理
    public bool hitFlag = false;

     //プレイヤーのHPを減らす処理(外部から呼び出せるようにpublicな関数にする)
     public void PlayerHitPointDown()
     {
        //↓PlayerHitPoint = PlayerHitPoint -1の処理を省略した書き方
        PlayerHitPoint--;
        Debug.Log(PlayerHitPoint);
     }

     void Update()
     {
        //プレイヤーが相手に当たったらHPを減らす処理を呼ぶ
        if(hitFlag == true)
        {
            //HPを減らす処理を呼ぶ
            PlayerHitPointDown();

            //PlayerHitPointの数+1回処理を行う
            PlayerHPUI[PlayerHitPoint].SetActive(false);

            hitFlag = false;
        }
        //HPの数によって表示するハートを変化させる
     }
}
