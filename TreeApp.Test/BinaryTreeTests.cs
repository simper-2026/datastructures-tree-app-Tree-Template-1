using TreeApp.Models;

namespace TreeApp.Test
{
    public class BinaryTreeTests
    {
        [Fact]
        public void Insert_AddsValue_MaintainsBSTProperty()
        {
            // Arrange
            var tree = new BinaryTree();

            // Act
            tree.Insert(10);
            tree.Insert(5);
            tree.Insert(15);
            tree.Insert(3);
            tree.Insert(7);

            // Assert
            Assert.Equal("3 5 7 10 15", tree.InOrder());
        }

        [Fact]
        public void Insert_IgnoresDuplicates()
        {
            // Arrange
            var tree = new BinaryTree();

            // Act
            tree.Insert(10);
            tree.Insert(10);
            tree.Insert(5);

            // Assert
            Assert.Equal("5 10", tree.InOrder());
        }

        [Fact]
        public void Height_EmptyTree_ReturnsMinusOne()
        {
            // Arrange
            var tree = new BinaryTree();

            // Act & Assert
            Assert.Equal(-1, tree.Height());
        }

        [Fact]
        public void Height_SingleNodeTree_ReturnsZero()
        {
            // Arrange
            var tree = new BinaryTree();
            tree.Insert(10);

            // Act & Assert
            Assert.Equal(0, tree.Height());
        }

        [Fact]
        public void Height_ComplexTree_ReturnsCorrectHeight()
        {
            // Arrange
            var tree = new BinaryTree();
            tree.Insert(10);
            tree.Insert(5);
            tree.Insert(15);
            tree.Insert(3);

            // Act & Assert
            Assert.Equal(2, tree.Height());
        }

        [Fact]
        public void ToMermaid_EmptyTree_ReturnsEmptyMessage()
        {
            // Arrange
            var tree = new BinaryTree();

            // Act
            string result = tree.ToMermaid();

            // Assert
            Assert.Contains("graph TD", result);
            Assert.Contains("Empty", result);
        }
        [Fact]
        public void ToMermaid_UnbalancedTree_IncludesPhantomNodes()
        {
            // Arrange
            var tree = new BinaryTree();
            tree.Insert(10);
            tree.Insert(5);
            // 5 only has a left child (if I add 3)
            tree.Insert(3);

            // Act
            string result = tree.ToMermaid();

            // Assert
            // 10 has 5 on left, nothing on right -> phantom on right of 10
            // 5 has 3 on left, nothing on right -> phantom on right of 5
            Assert.Contains("10 --> _ph0", result);
            Assert.Contains("5 --> _ph1", result);
            Assert.Contains("linkStyle 1 stroke:none", result);
            Assert.Contains("linkStyle 3 stroke:none", result);
        }
    }
}
