using System.Text;

namespace TreeApp.Models
{
    public class BinaryTree
    {
        private Node? Root { get; set; }

        public void Insert(int value)
        {
            Root = InsertRecursive(Root, value, null);
        }

        private Node InsertRecursive(Node? node, int value, Node? parent)
        {
            if (node == null)
            {
                return new Node(value, parent: parent);
            }

            if (value < node.Value)
            {
                node.Left = InsertRecursive(node.Left, value, node);
            }
            else if (value > node.Value)
            {
                node.Right = InsertRecursive(node.Right, value, node);
            }

            UpdateHeight(node);
            return node;
        }

        private void UpdateHeight(Node node)
        {
            int leftHeight = node.Left?.Height ?? -1;
            int rightHeight = node.Right?.Height ?? -1;
            node.Height = Math.Max(leftHeight, rightHeight) + 1;
        }

        public string InOrder()
        {
            StringBuilder sb = new StringBuilder();
            InOrderRecursive(Root, sb);
            return sb.ToString().Trim();
        }

        private void InOrderRecursive(Node? node, StringBuilder sb)
        {
            if (node != null)
            {
                InOrderRecursive(node.Left, sb);
                sb.Append(node.Value + " ");
                InOrderRecursive(node.Right, sb);
            }
        }

        public int Height()
        {
            return HeightRecursive(Root);
        }

        private int HeightRecursive(Node? node)
        {
            if (node == null)
            {
                return -1;
            }

            int leftHeight = HeightRecursive(node.Left);
            int rightHeight = HeightRecursive(node.Right);

            return Math.Max(leftHeight, rightHeight) + 1;
        }

        public string ToMermaid()
        {
            if (Root == null)
            {
                return "graph TD\n    Empty[Empty Tree]";
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("graph TD");
            
            int phantomCounter = 0;
            int edgeIndex = 0;
            List<string> styles = new List<string>();

            ToMermaidRecursive(Root, sb, ref phantomCounter, ref edgeIndex, styles);

            foreach (var style in styles)
            {
                sb.AppendLine(style);
            }

            return sb.ToString();
        }

        private void ToMermaidRecursive(Node node, StringBuilder sb, ref int phantomCounter, ref int edgeIndex, List<string> styles)
        {
            if (node.Left == null && node.Right == null)
            {
                return;
            }

            // If Left only, emit Left then Phantom
            if (node.Left != null && node.Right == null)
            {
                // Left child
                sb.AppendLine($"    {node.Value} --> {node.Left.Value}");
                edgeIndex++;

                // Phantom right
                string phId = $"_ph{phantomCounter++}";
                sb.AppendLine($"    {node.Value} --> {phId}[ ]");
                styles.Add($"    linkStyle {edgeIndex} stroke:none,stroke-width:0,fill:none");
                styles.Add($"    style {phId} fill:none,stroke:none,color:none");
                edgeIndex++;

                ToMermaidRecursive(node.Left, sb, ref phantomCounter, ref edgeIndex, styles);
            }
            // If Right only, emit Phantom then Right
            else if (node.Left == null && node.Right != null)
            {
                // Phantom left
                string phId = $"_ph{phantomCounter++}";
                sb.AppendLine($"    {node.Value} --> {phId}[ ]");
                styles.Add($"    linkStyle {edgeIndex} stroke:none,stroke-width:0,fill:none");
                styles.Add($"    style {phId} fill:none,stroke:none,color:none");
                edgeIndex++;

                // Right child
                sb.AppendLine($"    {node.Value} --> {node.Right.Value}");
                edgeIndex++;

                ToMermaidRecursive(node.Right, sb, ref phantomCounter, ref edgeIndex, styles);
            }
            // If both, emit Left then Right
            else if (node.Left != null && node.Right != null)
            {
                sb.AppendLine($"    {node.Value} --> {node.Left.Value}");
                edgeIndex++;
                sb.AppendLine($"    {node.Value} --> {node.Right.Value}");
                edgeIndex++;

                ToMermaidRecursive(node.Left, sb, ref phantomCounter, ref edgeIndex, styles);
                ToMermaidRecursive(node.Right, sb, ref phantomCounter, ref edgeIndex, styles);
            }
        }
    }
}
