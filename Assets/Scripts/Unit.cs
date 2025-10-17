using Battler2D.Configs;
using UnityEngine;

namespace Battler2D
{
    public enum UnitState
    {
        Idle,
        Moving,
        Attacking,
        Dead
    }

    public interface IUnitView
    {
        public void Init(UnitConfig config);
        public void Clear();
        public Vector3 Position { get; }
        public void SetDestination(Vector3 position);
        public void StopMoving();
        public float DistanceToDestination { get; }
        public bool IsMoving { get; }
        public void PlayAnimation(UnitState state);
        public bool IsAlive { get; }
    }

    public class Unit
    {
        private IUnitView _view;
        private UnitConfig _config;
        private UnitState _state;
        private Unit _target;
        private float _currentHealth;
        private float _attackCooldown;
        private bool _isEnemy;

        public bool IsAlive => _currentHealth > 0;
        public bool IsEnemy => _isEnemy;
        public Vector3 Position => _view.Position;
        public UnitState State => _state;

        public Unit(UnitConfig config, IUnitView view, bool isEnemy)
        {
            _config = config;
            _view = view;
            _isEnemy = isEnemy;
            _currentHealth = config.Health;
            _state = UnitState.Idle;
            _attackCooldown = 0f;
        }

        public void Update(float deltaTime)
        {
            if (!IsAlive)
            {
                if (_state != UnitState.Dead)
                {
                    _state = UnitState.Dead;
                    _view.StopMoving();
                    _view.PlayAnimation(UnitState.Dead);
                }
                return;
            }

            if (_attackCooldown > 0)
            {
                _attackCooldown -= deltaTime;
            }

            if (_target != null && !_target.IsAlive)
            {
                _target = null;
                _view.StopMoving();
                _state = UnitState.Idle;
            }

            switch (_state)
            {
                case UnitState.Idle:
                    _view.PlayAnimation(_state);
                    break;

                case UnitState.Moving:
                    UpdateMovement();
                    break;

                case UnitState.Attacking:
                    AttackTarget(deltaTime);
                    break;
            }
        }

        public void SetTarget(Unit target)
        {
            if (target != null && target.IsAlive && target._isEnemy != _isEnemy)
            {
                _target = target;
                _state = UnitState.Moving;
                _view.SetDestination(_target.Position);
            }
        }

        private void UpdateMovement()
        {
            if (_target == null)
            {
                _state = UnitState.Idle;
                _view.StopMoving();
                return;
            }

            float distanceToTarget = Vector3.Distance(Position, _target.Position);

            if (distanceToTarget <= _config.AttackRadius)
            {
                _state = UnitState.Attacking;
                _view.StopMoving();
                _view.PlayAnimation(_state);
                return;
            }

            if (_view.DistanceToDestination < 0.1f || distanceToTarget > _view.DistanceToDestination + 0.5f)
            {
                _view.SetDestination(_target.Position);
            }

            if (_view.IsMoving)
            {
                _view.PlayAnimation(UnitState.Moving);
            }
        }

        private void AttackTarget(float deltaTime)
        {
            if (_target == null || !_target.IsAlive)
            {
                _state = UnitState.Idle;
                return;
            }

            float distanceToTarget = Vector3.Distance(Position, _target.Position);

            if (distanceToTarget > _config.AttackRadius)
            {
                _state = UnitState.Moving;
                _view.SetDestination(_target.Position);
                return;
            }

            if (_attackCooldown <= 0)
            {
                _target.TakeDamage(_config.Damage);
                _attackCooldown = 1f / _config.AttackSpeed;
                _view.PlayAnimation(UnitState.Attacking);
            }
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;

            _currentHealth -= damage;
            if (_currentHealth <= 0)
            {
                _currentHealth = 0;
                _state = UnitState.Dead;
                _view.StopMoving();
                _view.PlayAnimation(UnitState.Dead);
            }
        }

        public void Clear() => _view.Clear();
    }
}
