using Battler2D.Configs;
using Battler2D.Views;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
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
        private bool _battleInProgress = false;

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
            _playerSquad = await _view.InitSquad(_playerSquad);
            PlaceSquad(_playerSquad, _playerUnits, false);
            
            _enemySquad.Formation[_config.RowCount / 2, _config.ColumnCount - 1] = _config.Units[UnityEngine.Random.Range(0, _config.Units.Count)].ID;
            PlaceSquad(_enemySquad, _enemyUnits, true);

            _battleInProgress = true;
            AssignTargets();
                         
            await Timer();

            _battleInProgress = false;
            ClearFields();
            Play();
        }

        public void Update(float deltaTime)
        {
            if (!_battleInProgress) return;

            foreach (var unit in _playerUnits)
            {
                if (unit.IsAlive)
                    unit.Update(deltaTime);
            }

            foreach (var unit in _enemyUnits)
            {
                if (unit.IsAlive)
                    unit.Update(deltaTime);
            }

            foreach (var unit in _playerUnits)
            {
                if (unit.IsAlive && unit.State == UnitState.Idle)
                {
                    AssignTarget(unit, _enemyUnits);
                }
            }

            foreach (var unit in _enemyUnits)
            {
                if (unit.IsAlive && unit.State == UnitState.Idle)
                {
                    AssignTarget(unit, _playerUnits);
                }
            }
        }

        private void AssignTargets()
        {
            foreach (var unit in _playerUnits)
            {
                AssignTarget(unit, _enemyUnits);
            }

            foreach (var unit in _enemyUnits)
            {
                AssignTarget(unit, _playerUnits);
            }
        }

        private void AssignTarget(Unit unit, List<Unit> enemies)
        {
            var aliveEnemies = enemies.Where(e => e.IsAlive).ToList();
            if (aliveEnemies.Count == 0) return;

            Unit closestEnemy = null;
            float minDistance = float.MaxValue;

            foreach (var enemy in aliveEnemies)
            {
                float distance = Vector3.Distance(unit.Position, enemy.Position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestEnemy = enemy;
                }
            }

            if (closestEnemy != null)
            {
                unit.SetTarget(closestEnemy);
            }
        }

        private async UniTask Timer()
        {
            var time = _config.RoundTime;
            while (time > 0.0f) 
            {
                _view.SetTime(time);
                time -= 1.0f;                
                await UniTask.WaitForSeconds(1f);

                var playerHasUnits = _playerUnits.Any(u => u.IsAlive);
                var enemyHasUnits = _enemyUnits.Any(u => u.IsAlive);

                if (!playerHasUnits || !enemyHasUnits)
                {
                    await UniTask.WaitForSeconds(2f);
                    break;
                }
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
                    units.Add(new Unit(unitConfig, unitView, isEnemy));                    
                }
            }
        }

        private void ClearFields()
        {
            ClearField(_enemyUnits);
            ClearField(_playerUnits);
        }

        private void ClearField(List<Unit> units)
        {
            for (var i = units.Count - 1; i >= 0; i--)
            {
                units[i].Clear();
                units.RemoveAt(i);
            }
        }
    }
}
