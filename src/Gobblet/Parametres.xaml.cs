using CommunityToolkit.Maui.Views;
namespace Gobblet;



public partial class Parametres : Popup
{
    private readonly BackgroundMusicService _musicService;
    public Parametres()
    {
        InitializeComponent();
        _musicService = Application.Current.Handler.MauiContext.Services.GetService<BackgroundMusicService>();

        EffetsSlider.Value = EffetSonoreManager.Volume;
        MusiqueSlider.Value = _musicService?.Volume ?? 1.0;
    }

    private void OnEffectsVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        EffetSonoreManager.Volume = (float)e.NewValue;
    }

    private void OnMusiqueVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        if (_musicService != null)
            _musicService.Volume = e.NewValue;
    }

    public void OnRetourClicked(object sender, EventArgs e)
    {
        this.Close();
    }
}
