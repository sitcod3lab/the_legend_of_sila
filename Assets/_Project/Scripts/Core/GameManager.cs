using UnityEngine;

namespace Kage.Core
{
    /// <summary>
    /// Persistent game manager. Created in Boot scene, DontDestroyOnLoad.
    /// Initializes ServiceLocator, loads settings, handles scene transitions.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance;

        [SerializeField] private bool _persistAcrossScenes = true;

        private ServiceLocator _services;
        private SettingsService _settings;
        private SaveSystem _saveSystem;
        private SceneLoader _sceneLoader;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            if (_persistAcrossScenes)
                DontDestroyOnLoad(gameObject);

            InitializeServices();
        }

        private void InitializeServices()
        {
            _services = new ServiceLocator();

            _settings = new SettingsService();
            _saveSystem = new SaveSystem();
            _sceneLoader = new SceneLoader();

            _services.Register<SettingsService>(_settings);
            _services.Register<SaveSystem>(_saveSystem);
            _services.Register<SceneLoader>(_sceneLoader);

            _settings.Load();
            _saveSystem.Load();
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }
    }
}
