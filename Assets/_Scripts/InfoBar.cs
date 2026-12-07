using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoBar : MonoBehaviour
{
    public GameObject hp;
    public GameObject atkDelay;
    public GameObject t_hp1;
    public GameObject t_hp2;
    public GameObject t_name1;
    public GameObject t_name2;
    public GameObject hpSprite;
    public GameObject slowIco;

    private float MaxHp;
    private bool Bot;

    private float coef;
    private float atkDelayCoef;
    private float atkDelayScl;
    private float atkDelayTime;

    private GameObject parnt;
    // Start is called before the first frame update
    void Awake()
    {
        parnt = transform.parent.transform.gameObject;
        transform.parent = null;
         parnt.GetComponent<Controll>().infoBar = gameObject;

        Bot = parnt.GetComponent<Controll>().Bot;
        if ( Bot == true ){ atkDelay.transform.parent.transform.localPosition += Vector3.up*999; }
    }

    // Update is called once per frame
    void Update()
    {
        if (parnt){
          transform.position = parnt.transform.position;

          if (parnt.GetComponent<Controll>().slowEffectTime > 0){
              slowIco.transform.localPosition = Vector3.zero;
          }else{
            slowIco.transform.localPosition = Vector3.up*999;
          }

        }else{
          Destroy(gameObject);
        }

        if (!Bot){
            if (atkDelayScl < atkDelayTime){
              atkDelayScl += Time.deltaTime;
              if (atkDelayScl > atkDelayTime) atkDelayScl = atkDelayTime;

              atkDelay.transform.localScale = new Vector3(atkDelayCoef * atkDelayScl, atkDelay.transform.localScale.y, atkDelay.transform.localScale.z);
            }
        }
    }



    public void SetHp(float maxHp, float curHp){
      if (coef == 0 || MaxHp != maxHp){
          coef = 1/maxHp;
          MaxHp = maxHp;
      }

      t_hp1.GetComponent<TextMesh>().text = (int)curHp+"";
      t_hp2.GetComponent<TextMesh>().text = (int)curHp+"";

      float scl = curHp * coef;
      hp.transform.localScale = new Vector3(scl, hp.transform.localScale.y, hp.transform.localScale.z);

      if (scl > 0 && scl <= 0.2f) hpSprite.GetComponent<SpriteRenderer>().color = new Color(1,0,0);
      if (scl > 0.2f && scl <= 0.5f) hpSprite.GetComponent<SpriteRenderer>().color = new Color(1,0.8f,0);
      if (scl > 0.5f) hpSprite.GetComponent<SpriteRenderer>().color = new Color(0,1,0);
    }

    public void SetAttackDelay(float Delays){
          atkDelayCoef = 1/Delays;
          atkDelayScl = 0;
          atkDelayTime = Delays;
    }

    public string RandomNickname(){
      string str = "";

      string names = "黑胡子,红胡子,独眼杰克,铁钩船长,血帆,黑珍珠,幽灵船,深海幽灵,怒涛,狂鲨,白鲸,海狼,破浪者,无风带,火药桶,老舵手,大副,炮手,咸鱼王,海上屠夫,珊瑚礁,海妖,北极星,南十字,暴风眼,雷神,沉船湾,银鸥,蓝鲸,章鱼,铁锚,罗盘,锚链,浪尖,潮汐,暗礁,海啸,漩涡,冰山,海雾,灯塔,海盗王,骷髅旗,独眼,刀疤,铁拳,钢牙,独狼,夜枭,寒鸦,黑鸦,白头,老兵,老海盗,小船长,见习水手,铜炮,铁炮,长矛,弯刀,短铳,猎手,掠夺者,征服者,航海家,探险家,寻宝人,金牙,银钩,铁面,无情,冷血,狂徒,暴徒,亡命徒,孤帆,远航,归航,灯塔守望,渔夫,老渔夫,水鬼,海怪,巨浪,浪人,船医,木匠,厨子,号手,鼓手,瞭望手,领航员,船长杰克,黑帆,红帆,白帆,破船,旧梦,远洋,深蓝,碧海,怒海,沧海,鲸落,鲨齿,鱼叉,渔网,海螺,贝壳,珍珠,海星,水母,海龟,螃蟹,龙虾,铁舵,黑风,白浪,暗流,礁石";
  		int rnd = Random.Range(0, 5);
  		string[] selectedName = names.Split(char.Parse(","));

  		if (rnd == 0)
  		{
  			rnd = Random.Range(113111, 983409);
  			str = "船长"+rnd;
  		}
  		else
  		{
  			str = selectedName[Random.Range(0, selectedName.Length)];
  		}


      //setNick(str);
      return str;
    }

    public void setNick(string str){
          t_name1.GetComponent<TextMesh>().text = str+"";
          t_name2.GetComponent<TextMesh>().text = str+"";

    }


}
