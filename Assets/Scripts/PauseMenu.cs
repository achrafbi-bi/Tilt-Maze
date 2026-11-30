using UnityEngine;
using UnityEngine.InputSystem;

namespace TiltMaze
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private GameObject panel;

        private bool _paused;

        private void Awake()
        {
            if (pauseAction == null) Debug.LogError(name + " : le champ 'pauseAction' est vide", this);
            if (panel == null) Debug.LogError(name + " : le champ 'panel' est vide", this);
            else panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (pauseAction == null) return;
            pauseAction.action.Enable();
            pauseAction.action.performed += OnPausePressed;
        }

        private void OnDisable()
        {
            if (pauseAction != null) pauseAction.action.performed -= OnPausePressed;
            if (_paused) SetPaused(false);   // jamais de scène suivante figée
        }

        private void OnPausePressed(InputAction.CallbackContext context) => SetPaused(!_paused);

        // Boutons : à relier dans l'événement OnClick.
        public void Resume() => SetPaused(false);

        public void Restart()
        {
            SetPaused(false);
            LevelLoader.Restart();
        }

        public void Quit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetPaused(bool paused)
        {
            _paused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (panel != null) panel.SetActive(paused);
            GameEvents.RaisePauseChanged(paused);
        }
    }
}