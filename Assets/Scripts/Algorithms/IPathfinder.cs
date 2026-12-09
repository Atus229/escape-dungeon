using System.Collections.Generic;
using EscapeDungeon.Maze;

namespace EscapeDungeon.Algorithms
{
    /// <summary>
    /// Contract cho các thuật toán tìm đường trên lưới mê cung.
    /// </summary>
    public interface IPathfinder
    {
        /// <summary>
        /// Tìm đường đi hợp lệ từ <paramref name="startCell"/> đến <paramref name="exitCell"/>.
        /// </summary>
        /// <returns>Danh sách các ô theo thứ tự từ điểm đầu đến đích, hoặc null nếu không có đường.</returns>
        List<MazeCell> FindPath(MazeGrid maze, MazeCell startCell, MazeCell exitCell);
    }
}