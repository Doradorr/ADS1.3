using System;

namespace Lab1_3
{
    public class BinaryTree
    {
        private TreeNode root;

        public void Add(Student student)
        {
            root = AddRecursive(root, student);
        }

        private TreeNode AddRecursive(
            TreeNode node,
            Student student)
        {
            if (node == null)
            {
                return new TreeNode(student);
            }

            // Сортування по прізвищу
            if (string.Compare(
                student.Surname,
                node.Data.Surname) < 0)
            {
                node.Left = AddRecursive(
                    node.Left,
                    student);
            }
            else
            {
                node.Right = AddRecursive(
                    node.Right,
                    student);
            }

            return node;
        }

        // Паралельний обхід (корінь -> ліво -> право)
        public void ParallelTraversal()
        {
            if (root == null)
            {
                Console.WriteLine(
                    "Дерево порожнє.");
                return;
            }

            Console.WriteLine(
                "\n=== ПАРАЛЕЛЬНИЙ ОБХІД ===");

            ParallelRecursive(root);
        }

        private void ParallelRecursive(
            TreeNode node)
        {
            if (node == null)
                return;

            node.Data.Print();

            ParallelRecursive(node.Left);
            ParallelRecursive(node.Right);
        }
    }
}
