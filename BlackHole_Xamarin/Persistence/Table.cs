using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using BlackHole.Model;

namespace BlackHole.Persistance
{
    public class Table
    {
        private Int32 _tablesize;
        public Int32 tablesize { get { return _tablesize; } set { _tablesize = value; } }
        private Int32[,] _fieldValues;
       

        public Table(Int32 size)
        {
            _tablesize = size;


            _fieldValues = new Int32[tablesize+2, tablesize+2];
            
        }

        public void setup()
        {
            for (Int32 i = 0; i < tablesize + 2; i++)
            {
                _fieldValues[i, 0] = -1;
                _fieldValues[i, tablesize + 2 - 1] = -1;
            }

            for (Int32 j = 0; j < tablesize + 2; j++)
            {
                _fieldValues[0, j] = -1;
                _fieldValues[tablesize + 2 - 1, j] = -1;
            }

            for (Int32 i = 0; i < _tablesize; i++)
            {
                for (Int32 j = 0; j < _tablesize; j++)
                {

                    if (i == j && i < _tablesize / 2 || j == _tablesize - (i + 1) && i < _tablesize / 2)
                    {
                        _fieldValues[i + 1, j + 1] = 1;

                    }
                    else if (i == j && i > _tablesize / 2 || j == _tablesize - (i + 1) && i > _tablesize / 2)
                    {
                        _fieldValues[i + 1, j + 1 ] = 2;
                    }
                    else if (_tablesize / 2 == i && _tablesize / 2 == j)
                    {
                        _fieldValues[i + 1, j +1] = 3;
                    }
                    else
                    {
                        _fieldValues[i + 1, j + 1] = 0;
                    }
                }
            }
        }

        public void setvalues(Int32[,] fvalue)
        {
            for (Int32 i = 0; i < tablesize + 2 ; i++)
            {
                _fieldValues[i, 0] = -1;
                _fieldValues[i, tablesize + 2 - 1] = -1;
            }

            for (Int32 j = 0; j < tablesize + 2; j++)
            {
                _fieldValues[0, j] = -1;
                _fieldValues[tablesize + 2 - 1, j] = -1;
            }


            for (Int32 i=1; i< tablesize + 1; i++)
            {
                for (Int32 j = 1; j < tablesize + 1; j++)
                {
                    _fieldValues[i,j] = fvalue[i-1,j-1];
                }
            }
        }

        public Int32 GetValue(Int32 x, Int32 y)
        {
            return _fieldValues[x+1, y+1];
        
        }
        /*
        public Int32 TrueGetValue(Int32 x, Int32 y)
        {
            return _fieldValues[x , y ];

        }
        */

        public bool move(Int32 x, Int32 y, Int32 d, Player player)
        {
            bool isBlackHole = false;
            switch (d)
            {
                case 1:
                    Int32 i1 = y + 1;
                    while(GetValue(x,i1)!=-1 && GetValue(x,i1)!=1 && GetValue(x, i1) != 2 && GetValue(x, i1) != 3)
                    {
                        i1++;

                    }
                    if (GetValue(x, i1) == 3)
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        isBlackHole = true;
                    }
                    else
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        _fieldValues[x + 1, i1] = (Int32)player;
                    }
                    break;
                case -1:
                    Int32 i2 = y - 1;
                    while(GetValue(x, i2) != -1 && GetValue(x, i2) != 1 && GetValue(x, i2) != 2 && GetValue(x, i2) != 3)
                    {
                        i2--;
                    }
                    if (GetValue(x, i2) == 3)
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        isBlackHole = true;
                    }
                    else
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        _fieldValues[x + 1, i2 + 2] = (Int32)player;
                    }
                    break;
                case 2:
                    Int32 i3 = x + 1;
                    while( GetValue(i3, y) != -1 && GetValue(i3, y) != 1 && GetValue(i3, y) != 2 && GetValue(i3, y) != 3)
                    {
                        i3++;
                        

                    }
                    if (GetValue(i3, y) == 3)
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        isBlackHole = true;
                    }
                    else
                    {
                        _fieldValues[x + 1 , y+1 ] = 0;
                        _fieldValues[i3, y + 1] = (Int32)player;
                    }
                    break;
                case -2:
                    Int32 i4 = x-1;
                    while( GetValue(i4, y) != -1 && GetValue(i4, y) != 1 && GetValue(i4, y) != 2 && GetValue(i4, y) != 3)
                    {
                        i4--;
                      

                    }
                    if (GetValue(i4, y) == 3)
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        isBlackHole = true;
                    }
                    else
                    {
                        _fieldValues[x + 1, y + 1] = 0;
                        _fieldValues[i4 + 2, y + 1] = (Int32)player;
                    }
                    break;
                default:
                    
                    break;
            }

            return isBlackHole;
        }


    }
}
