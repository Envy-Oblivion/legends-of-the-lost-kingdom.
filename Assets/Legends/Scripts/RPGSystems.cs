using UnityEngine;
using System;
using System.Collections.Generic;

namespace LegendsOfTheLostKingdom
{
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary, Mythic }
    [Serializable] public class InventoryEntry { public string itemName; public ItemRarity rarity; public int quantity; }
    public class InventorySystem : MonoBehaviour
    {
        public List<InventoryEntry> items=new List<InventoryEntry>();
        public void Add(string name,ItemRarity rarity,int count){var e=items.Find(x=>x.itemName==name);if(e==null)items.Add(new InventoryEntry{itemName=name,rarity=rarity,quantity=count});else e.quantity+=count;}
        public bool Remove(string name,int count){var e=items.Find(x=>x.itemName==name);if(e==null||e.quantity<count)return false;e.quantity-=count;if(e.quantity==0)items.Remove(e);return true;}
        public string Summary(){if(items.Count==0)return "Empty";return string.Join("\n",items.ConvertAll(x=>$"{x.itemName} x{x.quantity} ({x.rarity})"));}
    }

    public class QuestSystem : MonoBehaviour
    {
        public int goblinsDefeated; public bool bossDefeated; public bool crystalDiscovered;
        public string ActiveQuest => bossDefeated?"Valley secured — return to the village":$"Defeat the Valley Warden ({(bossDefeated?1:0)}/1)";
        public void OnEnemyDefeated(bool boss){if(boss)bossDefeated=true;else goblinsDefeated++;}
    }

    [Serializable] public class SaveData
    {
        public float[] position; public int level; public float xp,health; public List<InventoryEntry> items; public int goblins; public bool boss;
    }
    public class SaveSystem : MonoBehaviour
    {
        const string Key="LEGENDS_SAVE_V1";
        public void Save()
        {
            var s=GetComponent<PlayerStats>();var q=GetComponent<QuestSystem>();var inv=GetComponent<InventorySystem>();
            var d=new SaveData{position=new[]{transform.position.x,transform.position.y,transform.position.z},level=s.level,xp=s.xp,health=s.health,items=inv.items,goblins=q.goblinsDefeated,boss=q.bossDefeated};
            PlayerPrefs.SetString(Key,JsonUtility.ToJson(d));PlayerPrefs.Save();
        }
        public bool Load()
        {
            if(!PlayerPrefs.HasKey(Key))return false;
            var d=JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
            transform.position=new Vector3(d.position[0],d.position[1],d.position[2]);
            var s=GetComponent<PlayerStats>();s.level=d.level;s.xp=d.xp;s.health=d.health;
            var q=GetComponent<QuestSystem>();q.goblinsDefeated=d.goblins;q.bossDefeated=d.boss;
            var inv=GetComponent<InventorySystem>();inv.items=d.items??new List<InventoryEntry>();
            return true;
        }
    }
}
