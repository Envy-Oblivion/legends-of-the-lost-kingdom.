using UnityEngine;

namespace LegendsOfTheLostKingdom
{
    public class EnemyAI : MonoBehaviour
    {
        public float maxHealth=30, damage=6, detectionRange=14, attackRange=2.2f, moveSpeed=2.7f;
        public bool isBoss; public float health; Transform player; float attackTimer; int phase=1;
        void Start(){health=maxHealth; var p=GameObject.Find("Player"); if(p)player=p.transform;}
        void Update()
        {
            if(!player || health<=0)return;
            float d=Vector3.Distance(transform.position,player.position);
            if(d<detectionRange)
            {
                Vector3 dir=player.position-transform.position; dir.y=0;
                if(dir.sqrMagnitude>.1f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(dir),Time.deltaTime*5);
                if(d>attackRange)transform.position+=transform.forward*moveSpeed*(isBoss?1.15f:1)*Time.deltaTime;
                else if(Time.time>attackTimer){attackTimer=Time.time+(isBoss?1.3f:1.8f);var s=player.GetComponent<PlayerStats>();if(s)s.Damage(damage*(isBoss&&phase==2?1.5f:1));}
            }
            if(isBoss && health<maxHealth*.5f && phase==1){phase=2;moveSpeed=4.2f;damage*=1.35f;Debug.Log("Ashfang enters enraged phase!");}
        }
        public void TakeDamage(float amount,Vector3 source)
        {
            if(health<=0)return; health-=amount;
            if(health<=0)
            {
                var stats=GameObject.Find("Player")?.GetComponent<PlayerStats>(); if(stats)stats.AddXP(isBoss?250:35);
                var q=GameObject.Find("Player")?.GetComponent<QuestSystem>(); if(q)q.OnEnemyDefeated(isBoss);
                Destroy(gameObject);
            }
        }
    }
}
