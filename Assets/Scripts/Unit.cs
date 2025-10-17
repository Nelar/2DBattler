using Battler2D.Configs;
using UnityEngine;

namespace Battler2D
{
    public interface IUnitView
    {
        public void Init(UnitConfig config);
        public void Clear();
    }

    public class Unit
    {
        private IUnitView _view;
        private UnitConfig _config;
        public Unit(UnitConfig config, IUnitView view)
        {
            _config = config;
            _view = view;
        }

        public void Clear() => _view.Clear();
    }
}
