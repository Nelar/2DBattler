using Battler2D.Configs;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace Battler2D.Views
{
    public class UnitView : MonoBehaviour, IUnitView
    {
        [SerializeField]
        private SpriteRenderer _renderer;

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

        public int ID { get; private set; }

        public void SetSortinOrder(int order)
        {
            _renderer.sortingOrder = order;
        }

        public void Init(UnitConfig config) => ID = config.ID;

        public void Clear()
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
