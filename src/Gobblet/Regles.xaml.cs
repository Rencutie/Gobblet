using CommunityToolkit.Maui.Views;
namespace Gobblet;

public partial class Regles : Popup
{


    public Regles()
    {
        InitializeComponent();
        MainScrollView = this.FindByName<ScrollView>("MainScrollView");
    }

    public void OnRetourClicked(object sender, EventArgs e)
    {
        this.Close();
    }


    private async void OnSummaryClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is string sectionName)
        {
            var section = this.FindByName<Label>(sectionName);
            if (section != null)
            {
                await MainScrollView.ScrollToAsync(section, ScrollToPosition.Start, true);
            }
        }
    }
}
