using System;
using UnityEngine;
using UnityEngine.UI;

namespace _Game._Scripts.UI.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _quitButton;

        public event Action PlayClicked;
        public event Action QuitClicked;

        private void Awake()
        {
            _playButton.onClick.AddListener(() => PlayClicked?.Invoke());
            _quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
        }
    }
}