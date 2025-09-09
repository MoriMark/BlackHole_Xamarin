using BlackHole.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole_WPF2.ViewModel
{
    public class BlackHoleViewModel : ViewModelBase
    {
        public BlackHoleModel _model;

        public int size;

        private int selectx;
        private int selecty;

        public DelegateCommand ExitCommand { get; private set; }

        public DelegateCommand NewGame5x5Command { get; private set; }

        public DelegateCommand NewGame7x7Command { get; private set; }

        public DelegateCommand NewGame9x9Command { get; private set; }

        public DelegateCommand LoadGameCommand { get; private set; }

        public DelegateCommand SaveGameCommand { get; private set; }

        public event EventHandler? LoadGame;

        public event EventHandler? SaveGame;

        public event EventHandler? NewGame5x5;

        public event EventHandler? NewGame7x7;

        public event EventHandler? NewGame9x9;

        public ObservableCollection<BlackHoleTile> Fields { get; set; }

        public event EventHandler? ExitGame;

        public BlackHoleViewModel(BlackHoleModel model)
        {
            _model = model;

            _model.Sl += new EventHandler<Selection>(SelectionHandle);
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            //_model.GW += new EventHandler<GameWon>(GameWon);


            size =_model._Table.tablesize;

            NewGame5x5Command = new DelegateCommand(param => OnNewGame5x5());
            NewGame7x7Command = new DelegateCommand(param => OnNewGame7x7());
            NewGame9x9Command = new DelegateCommand(param => OnNewGame9x9());

            SaveGameCommand = new DelegateCommand(param => OnSaveGame());
            LoadGameCommand = new DelegateCommand(param => OnLoadGame());

            ExitCommand = new DelegateCommand(param => OnExitGame());


            Fields = new ObservableCollection<BlackHoleTile>();

            for (Int32 i = 0; i < _model._Table.tablesize; i++) // inicializáljuk a mezőket
            {
                for (Int32 j = 0; j < _model._Table.tablesize; j++)
                {
                    BlackHoleTile temp = new BlackHoleTile
                    {
                        SpaceColor = _model._Table.GetValue(i, j),
                        X = i,
                        Y = j,

                        Number = i * _model._Table.tablesize + j, // a gomb sorszáma, amelyet felhasználunk az azonosításhoz


                        //StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)))


                        // ha egy mezőre léptek, akkor jelezzük a léptetést, változtatjuk a lépésszámot
                    };
                    if (_model._Table.GetValue(i, j) == 1)
                    {
                        temp.StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)));
                    }
                    else
                    {
                        temp.StepCommand = new DelegateCommand(param => nothing());
                    }
                    Fields.Add(temp);
                    
                   
                }
            }
        }

        private void StepGame(Int32 index)
        {
            BlackHoleTile field = Fields[index];
            selectx= field.X;
            selecty= field.Y;

            _model.select(field.X, field.Y);

        }

        private void SelectionHandle(object? sender, Selection e)
        {

            foreach(BlackHoleTile field in Fields)
            {
                if(field.StepCommand != null)
                {
                    field.StepCommand.ChangeCommand(param => nothing());
                }
            }
            //OnPropertyChanged(nameof(Fields));

            Int32 a = 0;
            for (Int32 i = 0; i < 4; i++)
            {


                if (e.xs[i] != -1)
                {
                    foreach (BlackHoleTile field in Fields)
                    {
                        if(field.X== e.xs[i] && field.Y == e.ys[i])
                        {
                            if (field.StepCommand != null)
                            {
                                field.StepCommand.ChangeCommand(param => Selected(Convert.ToInt32(param)));
                            }
                            field.SpaceColor = 4;
                        }
                    }

                }
                else
                {
                    a++;
                }


            }
            //OnPropertyChanged(nameof(Fields));
            if (a == 4)
            {

                redraw();
            }

        }

        private void Selected(Int32 index)
        {
            BlackHoleTile field = Fields[index];

            _model.movedirection(selectx, selecty, field.X, field.Y);

            redraw();
        }

        private void redraw()
        {

            foreach (BlackHoleTile field in Fields)
            {
                field.SpaceColor = _model._Table.GetValue(field.X, field.Y);
                if (_model.CurrentPlayer == Player.Red)
                {
                    if(_model._Table.GetValue(field.X, field.Y) == 1)
                    {
                        if (field.StepCommand != null)
                        {
                            field.StepCommand.ChangeCommand(param => StepGame(Convert.ToInt32(param)));
                        }
                    }
                    else
                    {
                        if (field.StepCommand != null)
                        {
                            field.StepCommand.ChangeCommand(param => nothing());
                        }
                    }
                }
                if (_model.CurrentPlayer == Player.Blue)
                {
                    if (_model._Table.GetValue(field.X, field.Y) == 2)
                    {
                        if (field.StepCommand != null)
                        {
                            field.StepCommand.ChangeCommand(param => StepGame(Convert.ToInt32(param)));
                        }
                    }
                    else
                    {
                        if (field.StepCommand != null)
                        {
                            field.StepCommand.ChangeCommand(param => nothing());
                        }
                    }
                }
            }


        }

        private void nothing()
        {

            

        }

        private void Model_GameWon(object? sender, GameWon e)
        {
            foreach (BlackHoleTile field in Fields)
            {
                if (field.StepCommand != null)
                {
                    field.StepCommand.ChangeCommand(param => nothing());
                }
            }
        }

        private void OnExitGame()
        {
            ExitGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnSaveGame()
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnLoadGame()
        {
            LoadGame?.Invoke(this, EventArgs.Empty);
            redraw();
        }

        private void OnNewGame5x5()
        {
            NewGame5x5?.Invoke(this, EventArgs.Empty);
            _model.Sl += new EventHandler<Selection>(SelectionHandle);
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            Fields.Clear();
            for (Int32 i = 0; i < _model._Table.tablesize; i++) // inicializáljuk a mezőket
            {
                for (Int32 j = 0; j < _model._Table.tablesize; j++)
                {
                    BlackHoleTile temp = new BlackHoleTile
                    {
                        SpaceColor = _model._Table.GetValue(i, j),
                        X = i,
                        Y = j,

                        Number = i * _model._Table.tablesize + j, // a gomb sorszáma, amelyet felhasználunk az azonosításhoz


                        //StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)))


                        // ha egy mezőre léptek, akkor jelezzük a léptetést, változtatjuk a lépésszámot
                    };
                    if (_model._Table.GetValue(i, j) == 1)
                    {
                        temp.StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)));
                    }
                    else
                    {
                        temp.StepCommand = new DelegateCommand(param => nothing());
                    }
                    Fields.Add(temp);


                }
            }
        }

        private void OnNewGame7x7()
        {
            NewGame7x7?.Invoke(this, EventArgs.Empty);
            _model.Sl += new EventHandler<Selection>(SelectionHandle);
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            Fields.Clear();
            for (Int32 i = 0; i < _model._Table.tablesize; i++) // inicializáljuk a mezőket
            {
                for (Int32 j = 0; j < _model._Table.tablesize; j++)
                {
                    BlackHoleTile temp = new BlackHoleTile
                    {
                        SpaceColor = _model._Table.GetValue(i, j),
                        X = i,
                        Y = j,

                        Number = i * _model._Table.tablesize + j, // a gomb sorszáma, amelyet felhasználunk az azonosításhoz


                        //StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)))


                        // ha egy mezőre léptek, akkor jelezzük a léptetést, változtatjuk a lépésszámot
                    };
                    if (_model._Table.GetValue(i, j) == 1)
                    {
                        temp.StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)));
                    }
                    else
                    {
                        temp.StepCommand = new DelegateCommand(param => nothing());
                    }
                    Fields.Add(temp);


                }
            }
        }

        private void OnNewGame9x9()
        {
            NewGame9x9?.Invoke(this, EventArgs.Empty);
            _model.Sl += new EventHandler<Selection>(SelectionHandle);
            _model.GW += new EventHandler<GameWon>(Model_GameWon);
            Fields.Clear();
            for (Int32 i = 0; i < _model._Table.tablesize; i++) // inicializáljuk a mezőket
            {
                for (Int32 j = 0; j < _model._Table.tablesize; j++)
                {
                    BlackHoleTile temp = new BlackHoleTile
                    {
                        SpaceColor = _model._Table.GetValue(i, j),
                        X = i,
                        Y = j,

                        Number = i * _model._Table.tablesize + j, // a gomb sorszáma, amelyet felhasználunk az azonosításhoz


                        //StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)))


                        // ha egy mezőre léptek, akkor jelezzük a léptetést, változtatjuk a lépésszámot
                    };
                    if (_model._Table.GetValue(i, j) == 1)
                    {
                        temp.StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)));
                    }
                    else
                    {
                        temp.StepCommand = new DelegateCommand(param => nothing());
                    }
                    Fields.Add(temp);


                }
            }
        }

        public void reload()
        {
            Fields.Clear();
            for (Int32 i = 0; i < _model._Table.tablesize; i++) // inicializáljuk a mezőket
            {
                for (Int32 j = 0; j < _model._Table.tablesize; j++)
                {
                    BlackHoleTile temp = new BlackHoleTile
                    {
                        SpaceColor = _model._Table.GetValue(i, j),
                        X = i,
                        Y = j,

                        Number = i * _model._Table.tablesize + j, // a gomb sorszáma, amelyet felhasználunk az azonosításhoz


                        //StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)))


                        // ha egy mezőre léptek, akkor jelezzük a léptetést, változtatjuk a lépésszámot
                    };
                    if (_model._Table.GetValue(i, j) == 1)
                    {
                        temp.StepCommand = new DelegateCommand(param => StepGame(Convert.ToInt32(param)));
                    }
                    else
                    {
                        temp.StepCommand = new DelegateCommand(param => nothing());
                    }
                    Fields.Add(temp);


                }
            }
        }
    }
}
