using Menbers.Wst._01.Code.WagonAndStone.GameStart;
using UnityEngine;

namespace Menbers.Wst._01.Code.Maps.MapUI
{
    public class StartUI : MonoBehaviour
    {
        [SerializeField] private GameObject[] UIs;

        private void Start()
        {
            SetAllActive(false);
        }

        public void PushPlayBTN()
        {
            StartManager.Instance.StartAll();
            SetAllActive(true);
            gameObject.SetActive(false);
        }

        public void PushExitBTN()
        {
            Application.Quit();
        }

        public void SetAllActive(bool value)
        {
            foreach (GameObject item in UIs)
            {
                item.SetActive(value);
            }
        }

    }

}