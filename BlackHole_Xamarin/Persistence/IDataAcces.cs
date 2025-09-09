using BlackHole.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole.Persistance
{
    public interface IDataAcces
    {
        Table Load(String path, BlackHoleModel bm);

        void Save(String path, Table table, Player p, BlackHoleModel bm);
    }
}
