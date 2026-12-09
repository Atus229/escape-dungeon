namespace EscapeDungeon.Maze
{
    /// <summary>
    /// Contract cho các thuật toán sinh mê cung trên lưới 2D.
    /// </summary>
    public interface IMazeGenerator
    {
        /// <summary>
        /// Sinh cấu trúc mê cung bằng cách đục tường trên <paramref name="maze"/>.
        /// </summary>
        /// <param name="maze">Lưới mê cung đã khởi tạo kích thước và điểm bắt đầu.</param>
        void MazeGenerate(MazeGrid maze);
    }
}