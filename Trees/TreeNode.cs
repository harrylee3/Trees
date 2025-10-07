using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trees
{
    internal class TreeNode <T>
    {
        public T Value { get; set; }
        public List <TreeNode <T>> Children { get; set; }
        public TreeNode (T value)
        {
            Value = value;
            Children = new List <TreeNode<T>> ();
        }
        public void AddChild (TreeNode <T> child)
        {
            Children.Add (child);
        }
    }
}
