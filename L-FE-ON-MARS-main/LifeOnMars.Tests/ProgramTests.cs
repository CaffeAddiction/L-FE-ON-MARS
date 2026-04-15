using System;
using System.IO;
using System.Reflection;
using Xunit;

namespace LifeOnMars.Tests
{
    public class ProgramTests
    {
        private static MethodInfo GetMethod(string name)
        {
            var assembly = Assembly.Load(new AssemblyName("LifeOnMars"));
            var programType = assembly.GetType("Tigers.Program") ?? throw new InvalidOperationException("Type Tigers.Program not found");
            return programType.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static) ?? throw new InvalidOperationException($"Method {name} not found");
        }

        [Theory]
        [InlineData("ATGAAATAA", "DNA structure is OK.")]
        [InlineData("ATGAAATAATAG", "Gene structure error.")]
        public void Operation4_ValidatesStructure(string dna, string expected)
        {
            var method = GetMethod("Operation4");
            var result = method.Invoke(null, new object[] { dna.ToCharArray() });
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("ATGTTTTTTTAG", "TACAAAAAAATC")]
        [InlineData("ATGCGC", "TACGCG")]
        public void Operation6_ComplementsDNA(string dna, string expected)
        {
            var method = GetMethod("Operation6");
            var result = (char[])method.Invoke(null, new object[] { dna.ToCharArray() });
            Assert.Equal(expected.ToCharArray(), result);
        }

        [Fact]
        public void Operation8_DeletesCodonsCorrectly()
        {
            var method = GetMethod("Operation8");
            var result = (char[])method.Invoke(null, new object[] { "ATGAAATTTCCC".ToCharArray(), 2, 2 });
            Assert.Equal("ATGCCC".ToCharArray(), result);
        }

        [Fact]
        public void Operation9_InsertsCodonsCorrectly()
        {
            var method = GetMethod("Operation9");
            var result = (char[])method.Invoke(null, new object[] { "ATGAAATTT".ToCharArray(), "GGG" , 2 });
            Assert.Equal("ATGGGGAAATTT".ToCharArray(), result);
        }

        [Fact]
        public void Operation10_FindCodonSequence_ReturnsExpectedIndex()
        {
            var method = GetMethod("Operation10");
            // Use reflection to call and capture console output.
            var originalOut = Console.Out;
            try
            {
                using var writer = new System.IO.StringWriter();
                Console.SetOut(writer);
                method.Invoke(null, new object[] { "ATGAAATTTCCC".ToCharArray(), "AAA", 1 });
                var output = writer.ToString();
                Assert.Contains("Result          :\t2", output);
            }
            finally {
                Console.SetOut(originalOut);
            }
        }

        [Fact]
        public void Operation11_ReversesCodonsCorrectly()
        {
            var method = GetMethod("Operation11");
            var result = (char[])method.Invoke(null, new object[] { "ATGAAATTTCCC".ToCharArray(), 2, 2 });
            Assert.Equal("ATGTTTAAACCC".ToCharArray(), result);
        }
    }
}
