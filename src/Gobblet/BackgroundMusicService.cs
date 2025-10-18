using Plugin.Maui.Audio;

public class BackgroundMusicService
{
    private IAudioPlayer? _player;
    private bool _isPlaying = false;

    public double Volume
    {
        get => _player?.Volume ?? 1.0;
        set
        {
            if (_player != null)
                _player.Volume = (float)value;
        }
    }

    public async Task PlayAsync(string fileName)
    {
        if (_isPlaying) return;

        var file = await FileSystem.OpenAppPackageFileAsync(fileName);
        _player = AudioManager.Current.CreatePlayer(file);
        _player.Loop = true;
        _player.Volume = 1.0f; // volume par défaut
        _player.Play();
        _isPlaying = true;
    }

    public void Stop()
    {
        _player?.Stop();
        _isPlaying = false;
    }
}
