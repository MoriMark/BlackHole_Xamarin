using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole.Model
{
    public  class GameWon : EventArgs
    {
        private Player _player;
        public Player Player { get { return _player; } }

        private Boolean _isWon;

        public Boolean IsWon { get { return _isWon; } }

        public GameWon(Player player)
        {
            _player = player;
            _isWon = true;
        }
    }
}
