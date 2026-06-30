using VContainer;
using VContainer.Unity;

namespace Client.VContainer
{
    public class MainSceneLifetimeScope : LifetimeScope
    {
        // for example, you can register the following components
        // [SerializeField] private Field _field;
        // [SerializeField] private InputManager _inputManager;
        // [SerializeField] private TutorialController _tutorialController;
        protected override void Configure(IContainerBuilder builder)
        {
            // builder.RegisterInstance(_field).AsSelf();
            // builder.RegisterInstance(_inputManager).AsSelf();
            // builder.RegisterInstance(_tutorialController).AsSelf();

            base.Configure(builder);
        }
    }
}