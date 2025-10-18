
using CommunityToolkit.Maui.Views;
namespace Gobblet;
public partial class QuitterPartie : Popup
{
	public QuitterPartie()
	{
		InitializeComponent();
	}


	public void OnQuitterClicked(object sender, EventArgs e)
	{
        
		Close("Quitter");
        
    }
	public void OnQuitterSauverClicked(object sender, EventArgs e)
	{
		Close("Sauvegarder");
	}

	public void OnAnnulerClicked(object sender, EventArgs e)
    {
        Close("Annuler");
    }
}