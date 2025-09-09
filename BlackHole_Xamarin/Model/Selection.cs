using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole.Model
{
    public class Selection : EventArgs
    {
        private Int32[] _xs;
        private Int32[] _ys;

        public Int32[] xs { get { return _xs; } }
        public Int32[] ys { get { return _ys; } }

        public Selection(int[] xs, int[] ys)
        {
            _xs = xs;
            _ys = ys;
        }
    }
}
