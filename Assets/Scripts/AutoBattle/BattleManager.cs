using UnityEngine;
using System.Collections.Generic;

namespace AutoBattle
{
    public class BattleManager : MonoBehaviour
    {
        public List<UnitData> team1Data = new List<UnitData>();
        public List<UnitData> team2Data = new List<UnitData>();
        public Transform team1SpawnParent, team2SpawnParent;
        public int unitsPerType = 3;
        public float spacing = 2f;

        void Start()
        {
            SpawnTeam(team1Data, team1SpawnParent, Faction.Team1, 1);
            SpawnTeam(team2Data, team2SpawnParent, Faction.Team2, -1);
        }

        private void SpawnTeam(List<UnitData> teamData, Transform parent, Faction faction, int direction)
        {
            float startZ = -((unitsPerType - 1) * spacing) / 2f;

            for (int i = 0; i < teamData.Count; i++)
            {
                var data = teamData[i];
                int rowIndex = teamData.Count - 1 - i;
                
                for (int j = 0; j < unitsPerType; j++)
                {
                    float xPos = parent.position.x + (rowIndex * direction * 2.5f);
                    float zPos = parent.position.z + startZ + (j * spacing) + Random.Range(-0.5f, 0.5f);
                    Vector3 spawnPos = new Vector3(xPos, 0, zPos);
                    
                    GameObject prefab = data.unitPrefab ?? GameObject.CreatePrimitive(PrimitiveType.Cube);
                    GameObject go = Instantiate(prefab, spawnPos, Quaternion.identity, parent);
                    go.name = $"{data.unitName} {j} ({faction})";
                    
                    Unit unit = go.GetComponent<Unit>() ?? go.AddComponent<Unit>();
                    unit.Initialize(data);
                }
            }
        }
    }
}
