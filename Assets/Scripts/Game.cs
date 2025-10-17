using Battler2D.Configs;
using Battler2D.Views;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using Utils;

namespace Battler2D
{
    public interface IGameView
    {
        public UniTask<Squad> InitSquad(Squad squad);
        public UnitView AddUnit(UnitConfig prefab, bool isEnemy, int row, int column);
        public void SetTime(float time);
    }
    public class Game : IService
    {
        private IGameView _view;
        private GameConfig _config;
        private Squad _enemySquad;
        private Squad _playerSquad;

        private List<Unit> _enemyUnits = new List<Unit>();
        private List<Unit> _playerUnits = new List<Unit>();

        public Game(GameConfig config, IGameView view) => Init(config, view);
        public void Init(GameConfig config, IGameView view)
        {
            ServiceLocator.Instance.Register(config);
            _config = config;
            _view = view;
            _playerSquad = new Squad(_config.RowCount, _config.ColumnCount);
            _enemySquad = new Squad(_config.RowCount, _config.ColumnCount);
            Play();
        }

        private async void Play()
        {             
            //Init player            
            _playerSquad = await _view.InitSquad(_playerSquad);
            PlaceSquad(_playerSquad, _playerUnits, false);

            //Init enemy            
            _enemySquad.Formation[_config.RowCount / 2, _config.ColumnCount - 1] = _config.Units[UnityEngine.Random.Range(0, _config.Units.Count)].ID;
            PlaceSquad(_enemySquad, _enemyUnits, true);
            await Timer();
            ClearFields();
            Play();
        }

        private async UniTask Timer()
        {
            var time = _config.RoundTime;
            while (time > 0.0f) 
            {
                _view.SetTime(time);
                time -= 1.0f;                
                await UniTask.WaitForSeconds(1f);                
            }
        }

        private void PlaceSquad(Squad squad, List<Unit> units, bool isEnemy)
        {
            for (var r = 0; r < squad.RowCount; r++)
            {
                for (var c = 0; c < squad.ColumnCount; c++)
                {
                    if (squad.Formation[r, c] < 0) continue;

                    var unitConfig = _config.GetUnitByID(squad.Formation[r, c]);
                    var unitView = _view.AddUnit(unitConfig, isEnemy, r, c);
                    units.Add(new Unit(unitConfig, unitView));                    
                }
            }
        }

        private void ClearFields()
        {
            for (var i = _enemyUnits.Count - 1; i >= 0; i--) 
            {
                _enemyUnits[i].Clear();
                _enemyUnits.RemoveAt(i);
            }

            for (var i = _playerUnits.Count - 1; i >= 0; i--)
            {
                _playerUnits[i].Clear();
                _playerUnits.RemoveAt(i);
            }
        }
    }
}
