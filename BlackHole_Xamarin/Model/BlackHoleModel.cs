using BlackHole.Persistance;
using System.Linq.Expressions;
using System.Security.Cryptography;

namespace BlackHole.Model
{
    public class BlackHoleModel
    {
        private Int32 _RedPlayerNumber;
        public Int32 RedPlayerNumber { get { return _RedPlayerNumber; } set { _RedPlayerNumber = value; } }

        private Int32 _BluePlayerNumber;
        public Int32 BluePlayerNumber { get { return _BluePlayerNumber; } set { _BluePlayerNumber = value; } }

        public event EventHandler<Selection>? Sl;
        public event EventHandler<GameWon>? GW;

         private Player _currentPlayer;
        public Player CurrentPlayer
        {
            get { return _currentPlayer; }
            set { _currentPlayer = value; }
        }

        private Table _table;

        public BlackHoleModel(Int32 x, IDataAcces dataAccess)
        {
            _dataAccess = dataAccess;
            _table = new Table(x);
            _currentPlayer = Player.Red;
            _RedPlayerNumber = x-1;
            _BluePlayerNumber = x-1;
            _table.setup();
        }

        public Table _Table { get { return _table; }  }

        public void select(Int32 x, Int32 y)
        {
            Int32[] xs = new int[4];
            Int32[] ys = new int[4];
            
                   
                        if (_table.GetValue(x + 1, y) == 0 || _table.GetValue(x + 1, y)==3)
                        {
                            xs[0] = x + 1;
                            ys[0] = y;
                        } else {
                            xs[0] = -1; 
                            ys[0] = -1;
                        }
                        if (_table.GetValue(x- 1, y) == 0 || _table.GetValue(x - 1, y) == 3)
                        {
                            xs[1] = x - 1;
                            ys[1] = y;
                        }
                        else
                        {
                            xs[1] = -1;
                            ys[1] = -1;
                        }
                        if (_table.GetValue(x , y + 1) == 0 || _table.GetValue(x, y + 1) == 3)
                        {
                            xs[2] = x;
                            ys[2] = y + 1;
                        }
                        else
                        {
                            xs[2] = -1;
                            ys[2] = -1;
                        }
                        if (_table.GetValue(x, y-1) == 0 || _table.GetValue(x, y - 1) == 3)
                        {
                            xs[3] = x;
                            ys[3] = y-1;
                        }
                        else
                        {
                            xs[3] = -1;
                            ys[3] = -1;
                        }

                        Sl?.Invoke(this, new Selection(xs, ys));
                    
                  
                   
                        
                    
                 
        }

        public void movedirection(Int32 x, Int32 y, Int32 cx, Int32 cy)
        {
            bool isblackhole=false;
            if (x > cx)
            {
                isblackhole= _table.move(x, y, -2, CurrentPlayer);
            } 
            else if(x < cx)
            {
                isblackhole=_table.move(x, y, 2, CurrentPlayer);
            }
            else if(y > cy)
            {
                isblackhole = _table.move(x, y, -1, CurrentPlayer);
            }
            else if(y < cy)
            {
                isblackhole = _table.move(x, y, 1, CurrentPlayer);
            }
            else
            {
            }

            if (isblackhole && CurrentPlayer == Player.Red)
            {
                _RedPlayerNumber = _RedPlayerNumber - 1;
                if(RedPlayerNumber <= (_Table.tablesize - 1)/2)
                {
                    GW?.Invoke(this, new GameWon(CurrentPlayer));
                }
            }

            if (isblackhole && CurrentPlayer == Player.Blue)
            {
                _BluePlayerNumber = _BluePlayerNumber - 1;
                if (BluePlayerNumber <= (_Table.tablesize - 1) / 2)
                {
                    GW?.Invoke(this, new GameWon(CurrentPlayer));
                }
            }

            switch (CurrentPlayer)
            {
                case Player.Red:
                    _currentPlayer = Player.Blue;
                    break;
                case Player.Blue:
                    _currentPlayer = Player.Red;
                    break;
                default:
                    // code block
                    break;
            }
        }
        private IDataAcces _dataAccess;

        public  void SaveGame(String path)
        {
            if (_dataAccess == null)
                throw new InvalidOperationException("No data access is provided.");

             _dataAccess.Save(path, _table, CurrentPlayer, this);
        }

        public  void LoadGame(String path)
        {
            if (_dataAccess == null)
                throw new InvalidOperationException("No data access is provided.");

            _table = _dataAccess.Load(path, this);
            
            
        }

        
    }
    
}