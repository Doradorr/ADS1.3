namespace Lab1_3
{
    public class TreeNode
    {
        public Student Data;
        public TreeNode Left;
        public TreeNode Right;

        public TreeNode(Student student)
        {
            Data = student;
            Left = null;
            Right = null;
        }
    }
}
