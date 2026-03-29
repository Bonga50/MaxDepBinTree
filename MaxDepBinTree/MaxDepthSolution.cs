namespace MaxDepBinTree
{
    internal class MaxDepthSolution
    {
        public int MaxDepth(TreeNode root)
        {
            return Nautils(0, root);
        }

        public int Nautils(int n, TreeNode curr)
        {
            if (curr == null)
            {
                return n;
            }
            int xf = Nautils(n + 1, curr.left);
            int yf = Nautils(n + 1, curr.right);

            if (xf > yf)
            {
                return xf;
            }
            else
            {
                return yf;
            }


        }

    }

    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
}
