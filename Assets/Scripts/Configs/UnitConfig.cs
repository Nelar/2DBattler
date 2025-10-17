using Battler2D.Views;
using UnityEngine;

namespace Battler2D.Configs
{
    [CreateAssetMenu(fileName = "UnitConfig", menuName = "2DBattler/UnitConfig")]
    public class UnitConfig : ScriptableObject
    {
        [SerializeField]
        private int _id;
        [SerializeField]
        private float _health = 100f;
        [SerializeField]
        private float _damage = 10f;
        [SerializeField]
        private float _attackSpeed = 1f;
        [SerializeField]
        private float _attackRadius = 1f;
        [SerializeField]
        private float _moveSpeed = 1f;
        [SerializeField]
        private UnitView _prefab;

        public float Health => _health;
        public float Damage => _damage;
        public float AttackSpeed => _attackSpeed;
        public float AttackRadius => _attackRadius;
        public float MoveSpeed => _moveSpeed;
        public UnitView Prefab => _prefab;

        public int ID => _id;
    }
}
