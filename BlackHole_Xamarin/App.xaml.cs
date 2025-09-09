using System;
using System.Threading.Tasks;
using BlackHole.Model;
using BlackHole.Persistance;
using BlackHole_WPF2.ViewModel;
using BlackHole_Xamarin.View;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace BlackHole_Xamarin;

public partial class App : Xamarin.Forms.Application
{
    private IDataAcces _DataAcces; 
    private BlackHoleModel _model = null!;
    private GamePage _gamePage = null!;
    private BlackHoleViewModel _viewModel = null!;

    private Xamarin.Forms.NavigationPage _mainPage;

    public App()
    {
        _DataAcces = Xamarin.Forms.DependencyService.Get<IDataAcces>();

        _model = new BlackHoleModel(5, _DataAcces);
        _model.GW += new EventHandler<GameWon>(Model_GameWon);

        _viewModel = new BlackHoleViewModel(_model);
        _viewModel.NewGame5x5 += new EventHandler(ViewModel_NewGame5x5);
        _viewModel.NewGame7x7 += new EventHandler(ViewModel_NewGame7x7);
        _viewModel.NewGame9x9 += new EventHandler(ViewModel_NewGame9x9);
        _viewModel.ExitGame += new EventHandler(ViewModel_ExitGame);
        _viewModel.LoadGame += new EventHandler(ViewModel_LoadGame);
        _viewModel.SaveGame += new EventHandler(ViewModel_SaveGame);

        _gamePage = new GamePage();
        _gamePage.BindingContext = _viewModel;

        _mainPage = new Xamarin.Forms.NavigationPage(_gamePage); // egy navigációs lapot használunk fel a három nézet kezelésére

        Xamarin.Forms.Page MainPage = _mainPage;
    }

    
    /*
    private void View_Closing(object? sender, CancelEventArgs e)
    {


        if (MessageBox.Show("Biztos, hogy ki akar lépni?", "Sudoku", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
        {
            e.Cancel = true; // töröljük a bezárást

        }
    }
    */

    private void ViewModel_ExitGame(object? sender, System.EventArgs e)
    {
        _mainPage.PopAsync();
    }

    private void Model_GameWon(object? sender, GameWon e)
    {


        //MainPage.DisplayAlert("The " +  e.Player.ToString() + " player won!","Hello there!", null, "OK");
        _mainPage.PopAsync();
    }

    private void ViewModel_SaveGame(object sender, EventArgs e)
    {
        
    }

    private void ViewModel_LoadGame(object? sender, System.EventArgs e)
    {

        


    }

    private void ViewModel_NewGame5x5(object? sender, EventArgs e)
    {
        _model = new BlackHoleModel(5, new DataAcces());
        _model.GW += new EventHandler<GameWon>(Model_GameWon);
        _viewModel._model = _model;
        _viewModel.size = _model._Table.tablesize;

    }

    private void ViewModel_NewGame7x7(object? sender, EventArgs e)
    {
        _model = new BlackHoleModel(7, new DataAcces());
        _model.GW += new EventHandler<GameWon>(Model_GameWon);
        _viewModel._model = _model;
        _viewModel.size = _model._Table.tablesize;


    }

    private void ViewModel_NewGame9x9(object? sender, EventArgs e)
    {
        _model = new BlackHoleModel(9, new DataAcces());
        _model.GW += new EventHandler<GameWon>(Model_GameWon);
        _viewModel._model = _model;
        _viewModel.size = _model._Table.tablesize;


    }

    protected override void OnStart()
    {
        
    }

    protected override void OnSleep()
    {
        
    }

    protected override void OnResume()
    {
        

    }
}
