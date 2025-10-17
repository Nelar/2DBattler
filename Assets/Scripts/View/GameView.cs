using Battler2D.Configs;
using Battler2D.UI;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using Utils;

namespace Battler2D.Views
{
    public class GameView : MonoBehaviour, IGameView
    {
        [SerializeField]
        private float _rowOffset = 0.7f;
        [SerializeField]
        private float _columnOffset = 0.7f;

        [SerializeField]
        private GameConfig _gameConfig;
        [SerializeField]
        private Transform _player;
        [SerializeField]
        private Transform _enemy;
        [SerializeField]
        private UIFormationWindow _uiFormation;
        [SerializeField]
        private TMP_Text _time;

        private Game _game;

        private void Awake()
        {
            _game = new Game(_gameConfig, this);
            ServiceLocator.Instance.Register(_game);
        }

        private void Update()
        {
            if (_game != null)
            {
                _game.Update(Time.deltaTime);
            }
        }

        public async UniTask<Squad> InitSquad(Squad squad) => await _uiFormation.Show(squad);
        public UnitView AddUnit(UnitConfig config, bool isEnemy, int row, int column)
        {
            var parent = isEnemy ? _enemy : _player;
            var instance = Instantiate(config.Prefab, parent.parent);
            var offset = ((row % 2 == 0) ? 0f : -1f)*_rowOffset/2.0f;

            var posX = parent.transform.localPosition.x + (column * _rowOffset + offset) * (isEnemy ? -1f : 1f);
            var posY = parent.transform.localPosition.y - (row * _columnOffset);
            instance.transform.localPosition = new Vector3(posX, posY, 0);
            instance.transform.localScale = new Vector3(isEnemy ? 1f : -1f, 1f, 1f);
            return instance;
        }

        public void SetTime(float time) => _time.text = $"{time:00}";
    }
}
