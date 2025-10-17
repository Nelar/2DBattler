using Battler2D.Configs;
using Battler2D.Views;
using System;
using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Battler2D.UI
{
    public class UISquadField : MonoBehaviour
    {                
        [SerializeField]
        private UICell _cellPrefab;

        public Squad Squad => _squad;

        public Action<bool> OnReady = delegate { };

        private Squad _squad;

        private int _countUnits = 0;

        private UnitView _currentUnit;

        private List<UICell> _cells = new List<UICell>();

        public void Init(Squad squad)
        {
            var unitConfig = ServiceLocator.Instance.Get<GameConfig>().Units[0];
            _currentUnit = unitConfig.Prefab;
            _currentUnit.Init(unitConfig);
            _squad = squad;
            
            var rectTransform = GetComponent<RectTransform>();
            var width = _cellPrefab.GetComponent<RectTransform>().rect.width;
            var height = _cellPrefab.GetComponent<RectTransform>().rect.height;
            var borderWidth = _cellPrefab.BorderWidth;
            var rowCount = _squad.RowCount;
            var columntCount = _squad.ColumnCount - 1;

            var posY = rectTransform.rect.height - (rectTransform.rect.height - (rowCount / 2f) * height) / 2.0f;
            var cellOffset = Mathf.Sqrt(borderWidth * borderWidth + borderWidth * borderWidth);            

            for (int r = 0; r < rowCount; r++)
            {
                var columnCount = columntCount + (r % 2);
                var posX = (rectTransform.rect.width - columnCount * width + width / 2f) / 2.0f;
                if (r % 2 != 0) posX -= cellOffset / 2.0f;
                for (int c = 0; c < columnCount; c++)
                {
                    var instance = Instantiate(_cellPrefab, rectTransform);
                    instance.Init(r, c);
                    instance.name = $"Cell_{r}_{c}";
                    instance.GetComponent<RectTransform>().anchoredPosition = new Vector2(posX, posY);
                    posX += width + cellOffset;                    
                    instance.OnAdd = () => Add(instance);
                    instance.OnRemove = () => Remove(instance);
                    _cells.Add(instance);

                    if (_squad.Formation[r, c] >= 0)
                    {
                        Add(instance);
                        _countUnits++;
                    }
                }
                posY -= height / 2.0f + cellOffset / 2.0f;
            }

            if (_countUnits > 0) OnReady?.Invoke(true);
        }

        private void Add(UICell cell)
        {
            cell.AddUnit(_currentUnit);
            _squad.Formation[cell.Row, cell.Column] = _currentUnit.ID;
            _countUnits++;
            OnReady?.Invoke(true);
        }

        private void Remove(UICell cell)
        {
            cell.RemoveUnit();
            _squad.Formation[cell.Row, cell.Column] = -1;
            _countUnits--;
            if (_countUnits <= 0) OnReady?.Invoke(false);
        }
        
        public void Clear()
        {
            for( var i = _cells.Count - 1; i >= 0; i-- )
            {
                _cells[i].gameObject.SetActive(false);
                Destroy(_cells[i].gameObject);
                _cells.RemoveAt(i);
            }
        }
    }
}