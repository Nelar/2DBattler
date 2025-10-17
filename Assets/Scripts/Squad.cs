using UnityEngine;

namespace Battler2D
{
    public class Squad
    {
        public int RowCount { get; private set; }
        public int ColumnCount { get; private set; }

        public int[,] Formation { get; private set; }
        public Squad(int row, int column) => Init(row, column);

        public void Init(int row, int column)
        {
            RowCount = row;
            ColumnCount = column;
            Formation = new int[row, column];
            for (int r = 0; r < row; r++)
            {
                for (int c = 0; c < column; c++)
                {
                    Formation[r, c] = -1;
                }
            }
        }
    }
}