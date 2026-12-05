using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace LegendsOfTheLostKingdom
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Prototype world")]
        public int enemyCount = 7;
        public float worldSize = 90f;
        public Material groundMaterial;
        public Material playerMaterial;
        public Material enemyMaterial;
        public Material bossMaterial;

        void Awake()
        {
            Application.targetFrameRate = 60;
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
            BuildWorld();
            BuildPlayer();
            BuildEnemies();
            BuildUI();
        }

        void BuildWorld()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Green Valley - Ground";
            ground.transform.localScale = Vector3.one * (worldSize / 10f);
            ground.GetComponent<Renderer>().material = MakeMat(new Color(.19f,.34f,.18f));
            RenderSettings.ambientLight = new Color(.55f,.58f,.52f);
            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(48, -35, 0);

            for (int i=0;i<32;i++)
            {
                Vector3 p = new Vector3(Random.Range(-worldSize/2,worldSize/2),0,Random.Range(-worldSize/2,worldSize/2));
                if (p.magnitude < 9) continue;
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Tree trunk"; trunk.transform.position = p + Vector3.up*1.1f;
                trunk.transform.localScale = new Vector3(.35f,1.1f,.35f);
                trunk.GetComponent<Renderer>().material = MakeMat(new Color(.25f,.13f,.07f));
                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Tree canopy"; crown.transform.position = p + Vector3.up*2.7f;
                crown.transform.localScale = new Vector3(2.2f,2.8f,2.2f);
                crown.GetComponent<Renderer>().material = MakeMat(new Color(.12f,.29f,.12f));
                Destroy(crown.GetComponent<Collider>());
            }

            // A small ruined temple marks the first story objective.
            var temple = GameObject.CreatePrimitive(PrimitiveType.Cube);
            temple.name = "Ancient Temple"; temple.transform.position = new Vector3(0,2,23);
            temple.transform.localScale = new Vector3(10,4,2);
            temple.GetComponent<Renderer>().material = MakeMat(new Color(.36f,.36f,.39f));
            var crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crystal.name = "Awakening Crystal"; crystal.transform.position = new Vector3(0,5,23);
            crystal.transform.localScale = Vector3.one*1.8f;
            crystal.GetComponent<Renderer>().material = MakeMat(new Color(.1f,.8f,1f), .6f);
        }

        void BuildPlayer()
        {
            var hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hero.name = "Player"; hero.transform.position = new Vector3(0,1,0);
            hero.GetComponent<Renderer>().material = playerMaterial ? playerMaterial : MakeMat(new Color(.18f,.42f,.82f));
            Destroy(hero.GetComponent<Collider>());
            var cc = hero.AddComponent<CharacterController>();
            cc.height=2; cc.radius=.42f; cc.center=Vector3.up;
            hero.AddComponent<PlayerMotor>();
            hero.AddComponent<PlayerCombat>();
            hero.AddComponent<PlayerStats>();
            var camObj = new GameObject("Main Camera");
            camObj.tag="MainCamera";
            var cam=camObj.AddComponent<Camera>();
            cam.fieldOfView=62; camObj.AddComponent<AudioListener>();
            var follow=camObj.AddComponent<ThirdPersonCamera>();
            follow.target=hero.transform;
            var inv=hero.AddComponent<InventorySystem>();
            inv.Add("Worn Sword", ItemRarity.Common, 1);
            inv.Add("Healing Potion", ItemRarity.Uncommon, 3);
            hero.AddComponent<QuestSystem>();
            hero.AddComponent<SaveSystem>();
        }

        void BuildEnemies()
        {
            for(int i=0;i<enemyCount;i++)
            {
                Vector3 p=new Vector3(Random.Range(-worldSize/2,worldSize/2),1,Random.Range(12,worldSize/2));
                if(p.magnitude<15) p.z+=18;
                SpawnEnemy("Goblin Scout",p,22,4,false);
            }
            SpawnEnemy("Ashfang - Valley Warden",new Vector3(0,1,38),180,12,true);
        }

        void SpawnEnemy(string enemyName, Vector3 pos, float hp, float damage, bool boss)
        {
            var go=GameObject.CreatePrimitive(boss?PrimitiveType.Capsule:PrimitiveType.Capsule);
            go.name=enemyName; go.transform.position=pos;
            go.transform.localScale=boss?new Vector3(2.2f,2.7f,2.2f):Vector3.one;
            go.GetComponent<Renderer>().material=boss?(bossMaterial?bossMaterial:MakeMat(new Color(.55f,.12f,.12f))):(enemyMaterial?enemyMaterial:MakeMat(new Color(.3f,.48f,.18f)));
            var ai=go.AddComponent<EnemyAI>(); ai.maxHealth=hp; ai.damage=damage; ai.isBoss=boss;
        }

        void BuildUI()
        {
            var canvasGO=new GameObject("Mobile HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
            var hud=canvasGO.AddComponent<MobileHUD>();
            hud.Create();
        }

        Material MakeMat(Color c, float metallic=0)
        {
            var shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Standard");
            var m=new Material(shader); m.color=c; m.SetFloat("_Metallic",metallic); return m;
        }
    }
}
