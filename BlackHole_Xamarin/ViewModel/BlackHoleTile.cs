using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole_WPF2.ViewModel
{
    public class BlackHoleTile : ViewModelBase
    {
        private int _SpaceColor;

        
        public int SpaceColor
        {
            get { return _SpaceColor; }
            set
            {
                _SpaceColor = value;
                OnPropertyChanged();

            }
        }

       
        public Int32 X { get; set; }

        
        public Int32 Y { get; set; }

        
        public Int32 Number { get; set; }

        
        public DelegateCommand? StepCommand { get; set; }
    }
}

