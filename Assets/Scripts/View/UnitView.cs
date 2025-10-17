using Battler2D.Configs;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;
using Utils;

namespace Battler2D.Views
{
    public class UnitView : MonoBehaviour, IUnitView
    {
        [SerializeField]
        private SpriteRenderer _renderer;
        [SerializeField]
        private NavMeshAgent _agent;
        [SerializeField]
        private Animator _animator;

        [SerializeField]
        [AnimationClipPicker]
        private string _idle;
        [SerializeField]
        private Vector2 _idleOffset;
        [SerializeField]
        [AnimationClipPicker]
        private string _attack;
        [SerializeField]
        private Vector2 _attackOffset;
        [SerializeField]
        [AnimationClipPicker]
        private string _death;
        [SerializeField]
        private Vector2 _deathOffset;
        [SerializeField]
        [AnimationClipPicker]
        private string _move;
        [SerializeField]
        private Vector2 _moveOffset;

        private UnitState _currentState;

        public int ID { get; private set; }
        public Vector3 Position => transform.position;
        public float DistanceToDestination => _agent.remainingDistance;
        public bool IsMoving => _agent.velocity.magnitude > 0.1f;
        public bool IsAlive { get; private set; } = true;        

        private void Awake()
        {
            _agent.updateRotation = false;
            _agent.updateUpAxis = false;            
        }        

        public void SetSortinOrder(int order)
        {
            _renderer.sortingOrder = order;
        }

        public void Init(UnitConfig config)
        {
            ID = config.ID;
            _agent.speed = config.MoveSpeed;
            _agent.stoppingDistance = config.AttackRadius;
        }

        public void SetDestination(Vector3 position)
        {
            if (_agent.isActiveAndEnabled && _agent.isOnNavMesh)
            {
                _agent.SetDestination(position);
                if (position.x < Position.x)
                    transform.localScale = new Vector3(1f,1f, 1f);
                else
                    transform.localScale = new Vector3(-1f, 1f, 1f);
            }
        }
        public void StopMoving()
        {
            if (_agent.isActiveAndEnabled && _agent.isOnNavMesh)
            {
                _agent.ResetPath();
            }
        }

        public void PlayAnimation(UnitState state)
        {            
            if (_currentState == state) return;

            _currentState = state;

            string clipName = _currentState switch
            {
                UnitState.Idle => _idle,
                UnitState.Moving => _move,
                UnitState.Attacking => _attack,
                UnitState.Dead => _death,
                _ => _idle
            };

            _animator.Play(clipName);            

            Vector2 offset = _currentState switch
            {
                UnitState.Idle => _idleOffset,
                UnitState.Moving => _moveOffset,
                UnitState.Attacking => _attackOffset,
                UnitState.Dead => _deathOffset,
                _ => Vector2.zero
            };

            _renderer.transform.localPosition = offset;

            if (_currentState == UnitState.Dead)
            {
                IsAlive = false;
                _agent.enabled = false;
            }
        }

        public void Clear()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
