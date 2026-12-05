using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace LegendsOfTheLostKingdom
{
    public class MobileHUD : MonoBehaviour
    {
        PlayerMotor motor; PlayerCombat combat; PlayerStats stats; InventorySystem inventory; QuestSystem quests; SaveSystem save;
        Text status, questText; Image hpFill, xpFill; RectTransform stick; Vector2 stickStart;
        public void Create()
        {
            var player=GameObject.Find("Player"); motor=player.GetComponent<PlayerMotor>();combat=player.GetComponent<PlayerCombat>();stats=player.GetComponent<PlayerStats>();inventory=player.GetComponent<InventorySystem>();quests=player.GetComponent<QuestSystem>();save=player.GetComponent<SaveSystem>();
            status=Label("LV 1  |  HP 100/100",new Vector2(.02f,.93f),new Vector2(.4f,.99f),22);
            questText=Label("QUEST: Defeat the Valley Warden",new Vector2(.02f,.86f),new Vector2(.52f,.92f),18);
            Button("ATTACK",new Vector2(.82f,.08f),new Vector2(.98f,.22f),combat.LightAttack);
            Button("HEAVY",new Vector2(.68f,.08f),new Vector2(.81f,.19f),combat.HeavyAttack);
            Button("DODGE",new Vector2(.84f,.25f),new Vector2(.97f,.36f),combat.Dodge);
            Button("JUMP",new Vector2(.68f,.23f),new Vector2(.80f,.34f),motor.Jump);
            Button("BAG",new Vector2(.88f,.87f),new Vector2(.98f,.97f),ShowInventory);
            Button("SAVE",new Vector2(.77f,.87f),new Vector2(.87f,.97f),save.Save);
            Button("LOAD",new Vector2(.66f,.87f),new Vector2(.76f,.97f),()=>save.Load());
            CreateJoystick();
        }
        Text Label(string t,Vector2 min,Vector2 max,int size)
        {
            var go=new GameObject(t,typeof(RectTransform),typeof(Text));go.transform.SetParent(transform,false);
            var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            var x=go.GetComponent<Text>();x.text=t;x.font=Resources.GetBuiltinResource<Font>("Arial.ttf");x.fontSize=size;x.color=Color.white;x.fontStyle=FontStyle.Bold;return x;
        }
        void Button(string t,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
        {
            var go=new GameObject(t,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(transform,false);
            var r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=new Color(.08f,.1f,.16f,.8f);go.GetComponent<Button>().onClick.AddListener(action);
            var label=new GameObject("Text",typeof(Text));label.transform.SetParent(go.transform,false);var tr=label.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=Vector2.zero;tr.offsetMax=Vector2.zero;
            var tx=label.GetComponent<Text>();tx.text=t;tx.alignment=TextAnchor.MiddleCenter;tx.font=Resources.GetBuiltinResource<Font>("Arial.ttf");tx.fontSize=22;tx.color=Color.white;
        }
        void CreateJoystick()
        {
            var go=new GameObject("Virtual Joystick",typeof(RectTransform),typeof(Image),typeof(DragStick));go.transform.SetParent(transform,false);
            var r=go.GetComponent<RectTransform>();r.anchorMin=new Vector2(.04f,.08f);r.anchorMax=new Vector2(.25f,.38f);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=new Color(.1f,.1f,.1f,.35f);var ds=go.GetComponent<DragStick>();ds.motor=motor;
        }
        void ShowInventory(){Debug.Log("INVENTORY\n"+inventory.Summary());}
        void Update()
        {
            if(stats){status.text=$"LV {stats.level}  |  HP {Mathf.CeilToInt(stats.health)}/{stats.maxHealth}";questText.text="QUEST: "+quests.ActiveQuest;}
        }
    }

    public class DragStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public PlayerMotor motor; RectTransform rect;
        void Awake(){rect=GetComponent<RectTransform>();}
        public void OnPointerDown(PointerEventData e){OnDrag(e);}
        public void OnDrag(PointerEventData e)
        {
            Vector2 local;RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,e.position,e.pressEventCamera,out local);
            Vector2 v=new Vector2(local.x/rect.rect.width*2,local.y/rect.rect.height*2);
            motor.SetMove(Vector2.ClampMagnitude(v,1));
        }
        public void OnPointerUp(PointerEventData e){motor.SetMove(Vector2.zero);}
    }
}
