using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Utils;

namespace Battler2D.Configs
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "2DBattler/GameConfig")]
    public class GameConfig : ScriptableObject, IService
    {
        [SerializeField]
        private int _rowCount;
        [SerializeField]
        private int _columnCount;
        [SerializeField]
        private float _roundTime;
        [SerializeField]
        public List<UnitConfig> _units = new List<UnitConfig>();


        public int RowCount => _rowCount;
        public int ColumnCount => _columnCount;
        public float RoundTime => _roundTime;

        public List<UnitConfig> Units => _units;

        public UnitConfig GetUnitByID(int id) => Units.FirstOrDefault(x => x.ID == id);
    }
}
