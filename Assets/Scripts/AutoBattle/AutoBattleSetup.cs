using UnityEngine;
using System.Collections.Generic;

namespace AutoBattle
{
    public class AutoBattleSetup : MonoBehaviour
    {
        public GameObject meleePrefab, rangedPrefab, tankPrefab, supportPrefab;

        void Start()
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.transform.localScale = new Vector3(8, 1, 6);
            
            if (Camera.main != null)
            {
                Camera.main.transform.position = new Vector3(0, 30, -30);
                Camera.main.transform.rotation = Quaternion.Euler(55, 0, 0);
            }

            BattleManager bm = new GameObject("BattleManager").AddComponent<BattleManager>();
            bm.unitsPerType = 10;
            bm.spacing = 2.5f;

            bm.team1SpawnParent = new GameObject("Team1Spawn").transform;
            bm.team1SpawnParent.position = new Vector3(-15, 0, 0);
            bm.team2SpawnParent = new GameObject("Team2Spawn").transform;
            bm.team2SpawnParent.position = new Vector3(15, 0, 0);

            bm.team1Data = new List<UnitData>
            {
                CreateUnitData("Knight", tankPrefab, Faction.Team1, UnitRole.Tank, 250, 25, 2, 0.5f, 2.5f, Color.blue),
                CreateUnitData("Soldier", meleePrefab, Faction.Team1, UnitRole.Melee, 110, 11, 2, 1.0f, 3.5f, Color.blue),
                CreateUnitData("Cleric", supportPrefab, Faction.Team1, UnitRole.Support, 80, 15, 9, 1.0f, 3.0f, Color.white),
                CreateUnitData("Archer", rangedPrefab, Faction.Team1, UnitRole.Ranged, 80, 16, 13.5f, 1.0f, 3.0f, Color.cyan)
            };

            bm.team2Data = new List<UnitData>
            {
                CreateUnitData("Brute", tankPrefab, Faction.Team2, UnitRole.Tank, 250, 25, 2, 0.5f, 2.5f, Color.black),
                CreateUnitData("Grunt", meleePrefab, Faction.Team2, UnitRole.Melee, 110, 11, 2, 1.0f, 3.5f, Color.red),
                CreateUnitData("Shaman", supportPrefab, Faction.Team2, UnitRole.Support, 80, 15, 9, 1.0f, 3.0f, Color.yellow),
                CreateUnitData("Raider", rangedPrefab, Faction.Team2, UnitRole.Ranged, 80, 16, 13.5f, 1.0f, 3.0f, Color.magenta)
            };
        }

        private UnitData CreateUnitData(string name, GameObject prefab, Faction faction, UnitRole role, int health, int damage, float range, float rate, float speed, Color color)
        {
            UnitData data = ScriptableObject.CreateInstance<UnitData>();
            data.unitName = name;
            data.unitPrefab = prefab;
            data.faction = faction;
            data.role = role;
            data.maxHealth = health;
            data.attackDamage = damage;
            data.attackRange = range;
            data.attackRate = rate;
            data.moveSpeed = speed;
            data.unitColor = color;
            return data;
        }
    }
}
