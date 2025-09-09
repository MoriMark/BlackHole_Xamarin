using BlackHole.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BlackHole.Persistance
{
    public class DataAcces : IDataAcces
    {
        public Table Load(String path, BlackHoleModel bm)
        {
            try
            {
                using (StreamReader reader = new StreamReader(path)) 
                {
                    String line =  reader.ReadLine() ?? String.Empty;
                    String[] numbers = line.Split(' ');
                    Int32 tableSize = Int32.Parse(numbers[0]);
                    bm._Table.tablesize = tableSize;
                    if (numbers[1] == "Red")
                    {
                        bm.CurrentPlayer = Player.Red;
                    }
                    else
                    {
                        bm.CurrentPlayer = Player.Blue;
                    }
                    bm.RedPlayerNumber = Int32.Parse(numbers[2]);
                    bm.BluePlayerNumber = Int32.Parse(numbers[3]);
                    Int32[,] tablevalues = new Int32[tableSize, tableSize] ;
                 
                    Table table = new Table(tableSize);

                    for (Int32 i = 0; i < tableSize; i++)
                    {
                        line =  reader.ReadLine() ?? String.Empty;
                        numbers = line.Split(' ');

                        for (Int32 j = 0; j < tableSize; j++)
                        {
                            tablevalues[i, j] = Int32.Parse(numbers[j]);
                        }
                    }

                    table.setvalues(tablevalues);

                    return table;

                    
                }
            }
            catch
            {
                throw new BlackHoleDataException();
            }
        }


        public  void Save(String path, Table table, Player p, BlackHoleModel bm)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(path)) 
                {
                    writer.Write(table.tablesize); 
                     writer.WriteLine(" " + p.ToString() + " " + bm.RedPlayerNumber + " " + bm.BluePlayerNumber);
                    for (Int32 i = 0; i < table.tablesize; i++)
                    {
                        for (Int32 j = 0; j < table.tablesize; j++)
                        {
                            writer.Write(table.GetValue(i,j) + " ");
                        }
                         writer.WriteLine();
                    }

                
                }
            }
            catch
            {
                throw new BlackHoleDataException();
            }
        }
    }
}
