using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillPanel : MonoBehaviour
{
    public Sprite[] SkillIco;
    public string[] skillText;

    private GameObject Character;
    public GameObject[] SkillObject;


    public int[] SkillNum;

    void Awake()
    {
      skillText[0] = "双重*攻击";
      skillText[1] = "三重*攻击";
      skillText[2] = "快速*装填";
      skillText[3] = "子弹*速度";
      skillText[4] = "精准度";
      skillText[5] = "攻击*范围";
      skillText[6] = "移动*速度";
      skillText[7] = "机动性";
      skillText[8] = "伤害*提升";

      Character = GameObject.Find("GameManager").GetComponent<GameManager>().Character;

      var rndOk = 0;
      var rndTemp = -1;
      SkillNum[0] = SkillObject[0].GetComponent<SkillRandom>().SetSkill();

      while (rndOk == 0){
        rndTemp = SkillObject[1].GetComponent<SkillRandom>().SetSkill();
        if (rndTemp != SkillNum[0]){
          SkillNum[1] = rndTemp;
          rndOk = 1;
        }
      }
      rndOk = 0;

      while (rndOk == 0){
        rndTemp = SkillObject[2].GetComponent<SkillRandom>().SetSkill();
        if (rndTemp != SkillNum[0] && rndTemp != SkillNum[1]){
          SkillNum[2] = rndTemp;
          rndOk = 1;
        }
      }

    }

    // Update is called once per frame
    public void SkillEffect(int numSkill)
    {
      GameObject.Find("s_select2").GetComponent<AudioSource>().Play();
      if (Character) {
        if (numSkill == 0){   /// DOUBLE ATTACK
          Character.GetComponent<Controll>().numberShots = 2;
        }

        if (numSkill == 1){   /// TRIPLE ATTACK
          Character.GetComponent<Controll>().numberShots = 3;
        }

        if (numSkill == 2){   /// DELAY ATTACK
          Character.GetComponent<Controll>().attackDelay -= 0.5f;
          if (Character.GetComponent<Controll>().attackDelay < 1f) Character.GetComponent<Controll>().attackDelay = 1f;
        }

        if (numSkill == 3){   /// BULLET SPEED
          Character.GetComponent<Controll>().bulletSpeed += 0.3f;
          if (Character.GetComponent<Controll>().bulletSpeed > 3f) Character.GetComponent<Controll>().bulletSpeed = 3f;
        }

        if (numSkill == 4){   /// ACCURACY
          Character.GetComponent<Controll>().accuracy -= 3f;
          if (Character.GetComponent<Controll>().accuracy < 0.2f) Character.GetComponent<Controll>().accuracy = 0.2f;
        }

        if (numSkill == 5){   /// ATTACK RANGE
          Character.GetComponent<Controll>().attackRange += 2f;
          Character.GetComponent<Controll>().SetAttackRange();
        }

        if (numSkill == 6){   /// MOVEMENT SPEED
          Character.GetComponent<Controll>().speed += 1.5f;
          if (Character.GetComponent<Controll>().speed > 15) Character.GetComponent<Controll>().speed = 15;
        }

        if (numSkill == 7){   /// MOBILITY
          Character.GetComponent<Controll>().mobility += 3f;
          if (Character.GetComponent<Controll>().mobility > 20) Character.GetComponent<Controll>().mobility = 20;
        }

        if (numSkill == 8){   /// DAMAGE
          Character.GetComponent<Controll>().damage *= 1.12f;
        }
      }


      Destroy(transform.parent.transform.gameObject);
    }
}
