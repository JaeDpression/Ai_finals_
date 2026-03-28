using UnityEngine;

namespace AutoBattle
{
    public enum Faction { Team1, Team2 }
    public enum UnitRole { Tank, Melee, Support, Ranged }

    [CreateAssetMenu(fileName = "NewUnitData", menuName = "AutoBattle/UnitData")]
    public class UnitData : ScriptableObject
    {
        public string unitName;
        public GameObject unitPrefab;
        public Faction faction;
        public UnitRole role;
        public int maxHealth = 100;
        public int attackDamage = 10;
        public float attackRange = 2f;
        public float attackRate = 1.0f;
        public float moveSpeed = 3.5f;
        public Color unitColor = Color.white;
    }
}
