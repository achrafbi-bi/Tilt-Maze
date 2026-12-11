using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace TiltMaze
{
    public class PauseMenu : MonoBehaviour
    {
        [SerializeField] private InputActionReference pauseAction;
        [SerializeField] private GameObject panel;
        [SerializeField] private Slider tiltSlider;

        private bool _paused;

        private void Awake()
        {
            if (pauseAction == null) Debug.LogError(name + " : le champ 'pauseAction' est vide", this);
            if (panel == null) Debug.LogError(name + " : le champ 'panel' est vide", this);
            else panel.SetActive(false);

            if (tiltSlider == null)
            {
                Debug.LogError(name + " : le champ 'tiltSlider' est vide", this);
            }
            else
            {
                tiltSlider.minValue = TiltLimit.Min;
                tiltSlider.maxValue = TiltLimit.Max;
                tiltSlider.onValueChanged.AddListener(OnTiltSliderChanged);
            }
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
            if (_paused) SetPaused(false);
        }

        private void OnDestroy()
        {
            if (tiltSlider != null)
                tiltSlider.onValueChanged.RemoveListener(OnTiltSliderChanged);
        }

        private void OnPausePressed(InputAction.CallbackContext context) => SetPaused(!_paused);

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
            AppQuit.Quit();
#endif
        }

        private void SetPaused(bool paused)
        {
            _paused = paused;
            Time.timeScale = paused ? 0f : 1f;

            if (paused && tiltSlider != null)
                tiltSlider.value = TiltSettings.MaxTilt;

            if (panel != null) panel.SetActive(paused);
            GameEvents.RaisePauseChanged(paused);
        }

        private void OnTiltSliderChanged(float value)
        {
            TiltSettings.Set(value);
        }
    }
}