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
        public UnitView AddUnit(UnitView prefab, bool isEnemy, int row, int column);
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
            Play();
        }

        private async void Play() 
        {             
            //Init player
            _playerSquad = new Squad(_config.RowCount, _config.ColumnCount);
            _playerSquad = await _view.InitSquad(_playerSquad);
            PlaceSquad(_playerSquad, _playerUnits, false);

            //Init enemy
            _enemySquad = new Squad(_config.RowCount, _config.ColumnCount);
            _enemySquad.Formation[0, _config.ColumnCount / 2] = _config.Units[UnityEngine.Random.Range(0, _config.Units.Count)].ID;
            PlaceSquad(_enemySquad, _enemyUnits, true);
        }

        private void PlaceSquad(Squad squad, List<Unit> units, bool isEnemy)
        {
            for (var r = 0; r < squad.RowCount; r++)
            {
                for (var c = 0; c < squad.ColumnCount; c++)
                {
                    if (squad.Formation[r, c] < 0) continue;

                    var unitConfig = _config.GetUnitByID(squad.Formation[r, c]);
                    var unitView = _view.AddUnit(unitConfig.Prefab, isEnemy, r, c);
                    units.Add(new Unit(unitConfig, unitView));                    
                }
            }
        }
    }
}
