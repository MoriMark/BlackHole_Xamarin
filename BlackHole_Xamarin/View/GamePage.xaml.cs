using DLToolkit.Forms.Controls;


using Xamarin.Forms;


namespace BlackHole_Xamarin.View
{
    
    public partial class GamePage : Xamarin.Forms.ContentPage
    {
        public GamePage()
        {
            InitializeComponent();
            FlowListView.Init();
        }
    }
}