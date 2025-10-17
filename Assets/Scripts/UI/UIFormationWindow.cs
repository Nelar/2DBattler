using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Battler2D.UI
{
    public class UIFormationWindow : MonoBehaviour
    {
        [SerializeField]
        private UISquadField _squadField;
        [SerializeField]
        private Button _continueBtn;

        private void Awake()
        {                    
            _squadField.OnReady = isReady=> _continueBtn.gameObject.SetActive(isReady);
        }

        public async UniTask<Squad> Show(Squad squad)
        {
            var isContinue = false;
            _continueBtn.gameObject.SetActive(false);            
            gameObject.SetActive(true);
            _continueBtn.onClick.AddListener(() => isContinue = true);            
            _squadField.Init(squad);
            await UniTask.WaitWhile(() => false == isContinue);
            _continueBtn.onClick.RemoveAllListeners();
            _squadField.Clear();
            gameObject.SetActive(false);
            return _squadField.Squad;
        }
    }
}
