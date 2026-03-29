using System;
using System.Collections.Generic;
using System.Text;

namespace MaxDepBinTree
{
    internal class LeafSimilarSolution
    {
        public bool LeafSimilar(TreeNode root1, TreeNode root2)
        {
            List<int> nums1 = new List<int>();
            List<int> nums2 = new List<int>();
            
            Hecrim(ref nums1, root1);
            Hecrim(ref nums2, root2);

            if (nums1.Count!=nums2.Count)
            {
                return false;
            }

            for (int i = 0; i < nums1.Count; i++)
            {
                if (nums1[i] != nums2[i])
                {
                    return false;
                }

            }
            return true;
        }

        public TreeNode Hecrim(ref List<int> nums,TreeNode curr)
        {
            if (curr == null)
            {
                return null;
            }

            TreeNode xf = Hecrim(ref nums, curr.left);
            TreeNode yf = Hecrim(ref nums, curr.right);

            if (xf == null && yf == null)
            {
                nums.Add(curr.val);
            }

            return curr;
        }

        
    }
}
