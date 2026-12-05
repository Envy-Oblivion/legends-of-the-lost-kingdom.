using UnityEngine;
using UnityEngine.EventSystems;

namespace LegendsOfTheLostKingdom
{
    public class PlayerMotor : MonoBehaviour
    {
        public float moveSpeed=5.5f, rotationSpeed=12f, gravity=-22f, jumpHeight=1.2f;
        CharacterController controller; Vector3 vertical; Vector2 moveInput;
        void Awake(){ controller=GetComponent<CharacterController>(); }
        public void SetMove(Vector2 v){ moveInput=Vector2.ClampMagnitude(v,1); }
        void Update()
        {
            Vector3 forward=Camera.main?Camera.main.transform.forward:Vector3.forward; forward.y=0; forward.Normalize();
            Vector3 right=Camera.main?Camera.main.transform.right:Vector3.right; right.y=0; right.Normalize();
            Vector3 move=forward*moveInput.y+right*moveInput.x;
            if(move.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(move),rotationSpeed*Time.deltaTime);
            if(controller.isGrounded && vertical.y<0) vertical.y=-2;
            vertical.y+=gravity*Time.deltaTime;
            controller.Move((move*moveSpeed+vertical)*Time.deltaTime);
        }
        public void Jump(){ if(controller.isGrounded) vertical.y=Mathf.Sqrt(jumpHeight*-2*gravity); }
    }

    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target; public float distance=6, height=2.8f, sensitivity=.18f;
        float yaw, pitch=17;
        void LateUpdate()
        {
            if(!target)return;
            if(Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject())
            { yaw+=Input.GetAxis("Mouse X")*sensitivity*5; pitch-=Input.GetAxis("Mouse Y")*sensitivity*4; }
            pitch=Mathf.Clamp(pitch,5,55);
            Quaternion rot=Quaternion.Euler(pitch,yaw,0);
            Vector3 desired=target.position+Vector3.up*height-rot*Vector3.forward*distance;
            transform.position=Vector3.Lerp(transform.position,desired,Time.deltaTime*12);
            transform.rotation=rot;
        }
        public void Rotate(float delta){yaw+=delta*sensitivity;}
    }

    public class PlayerStats : MonoBehaviour
    {
        public int level=1; public float xp=0, xpToNext=100, maxHealth=100, health=100, maxMana=60, mana=60, maxStamina=100, stamina=100;
        public void AddXP(float amount)
        {
            xp+=amount;
            while(xp>=xpToNext){xp-=xpToNext;level++;xpToNext*=1.35f;maxHealth+=12;health=maxHealth;Debug.Log("Level up! "+level);}
        }
        public void Damage(float amount){health=Mathf.Max(0,health-amount);}
        public void Heal(float amount){health=Mathf.Min(maxHealth,health+amount);}
    }

    public class PlayerCombat : MonoBehaviour
    {
        public float attackRange=3.2f, lightDamage=12, heavyDamage=26, attackCooldown=.45f;
        float nextAttack;
        public void LightAttack(){Attack(lightDamage);}
        public void HeavyAttack(){Attack(heavyDamage);}
        void Attack(float damage)
        {
            if(Time.time<nextAttack)return; nextAttack=Time.time+attackCooldown;
            Collider[] hits=Physics.OverlapSphere(transform.position+transform.forward*1.2f,attackRange);
            foreach(var h in hits){var enemy=h.GetComponent<EnemyAI>(); if(enemy) enemy.TakeDamage(damage,transform.position);}
        }
        public void Dodge(){var cc=GetComponent<CharacterController>(); cc.Move(transform.forward*2.6f);}
        public void Block(){ }
    }
}
