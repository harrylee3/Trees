using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trees
{
    internal class Tree <T>
    {
        public TreeNode <T> Root { get; set; }
        public Tree (T rootValue)
        {
            Root = new TreeNode <T> (rootValue);
        }
    }
}
