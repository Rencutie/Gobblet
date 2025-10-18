using Microsoft.Extensions.DependencyInjection;

namespace Gobblet
{
    public partial class App : Application
    {
        private readonly IServiceProvider serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            this.serviceProvider = serviceProvider;
            var musicService = serviceProvider.GetService<BackgroundMusicService>();
            _ = musicService?.PlayAsync("background.mp3");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}