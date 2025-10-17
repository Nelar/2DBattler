using Battler2D.Views;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI.ProceduralImage;

namespace Battler2D.UI
{
    public class UICell : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField]
        private Vector3 _unitScale;
        [SerializeField]
        private Vector3 _unitOffset;

        public Action OnAdd = delegate { };
        public Action OnRemove = delegate { };

        public int Row { get; private set; }
        public int Column { get; private set; }

        public float BorderWidth { get; private set; }

        private UnitView _unit;
        private int _canvasSorting;

        private void OnValidate() => BorderWidth = GetComponentInChildren<ProceduralImage>().BorderWidth;

        public void Init(int row, int column)
        {
            _canvasSorting = GetComponentInParent<Canvas>().sortingOrder + 1;
            Row = row;
            Column = column;
        }
        public bool AddUnit(UnitView unit)
        {
            if (_unit != null) return false;

            _unit = Instantiate(unit, transform);
            _unit.gameObject.SetActive(true);
            _unit.transform.localPosition = _unitOffset;
            _unit.transform.localScale = new Vector3(-_unitScale.x, _unitScale.y, _unitScale.z);
            _unit.SetSortinOrder(_canvasSorting + Row);
            return true;
        }
        public bool RemoveUnit()
        {
            if (_unit == null) return false;

            _unit.gameObject.SetActive(false);
            Destroy(_unit);
            _unit = null;
            return true;
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                OnAdd?.Invoke();
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                OnRemove?.Invoke();
            }
        }
    }
}
