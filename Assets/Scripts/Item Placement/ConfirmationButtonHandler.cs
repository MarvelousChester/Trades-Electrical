using UnityEngine;
using UnityEngine.UI;

namespace VARLab.TradesElectrical
{
    public class ConfirmationButtonHandler : MonoBehaviour
    {
        [SerializeField] private Button confirmBtn;
        //[SerializeField] private Button undoBtn;

        private Item[] items;

        private void Awake()
        {
            items = FindObjectsByType<Item>(sortMode: FindObjectsSortMode.None,
                findObjectsInactive: FindObjectsInactive.Include);
            ShowButtons(false);
            confirmBtn.onClick.AddListener(() => ShowButtons(false));
            //undoBtn.onClick.AddListener(() => ShowButtons(false));
        }

        private void OnEnable()
        {
            foreach (Item item in items)
            {
                item.Confirming += OnPlacementConfirming;
            }
        }

        private void OnDisable()
        {
            foreach (Item item in items)
            {
                item.Confirming -= OnPlacementConfirming;
            }
        }

        private void OnPlacementConfirming(Item item)
        {
            ShowButtons(true);
            confirmBtn.onClick.AddListener(item.ConfirmPlacement);
            //undoBtn.onClick.AddListener(item.UndoPlacement);
        }

        private void ShowButtons(bool show)
        {
            confirmBtn.gameObject.SetActive(show);
            //undoBtn.gameObject.SetActive(show);
        }
    }
}
