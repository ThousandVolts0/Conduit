using Conduit.Engine.Mathematics;
using System;
using System.Collections.Generic;
using System.Text;

namespace Conduit.Engine.Tests.ColorTests
{
    public class ColorConstructors
    {
        [Theory]
        [InlineData("#3bc460")]
        [InlineData("3bc460")]
        [InlineData("3bc460FF")]
        [InlineData("#3bc460FF")]
        public void Color_HexConstructor_SetsExpectedComponents(string hex)
        {
            Color color = new Color(hex);

            Assert.Equal(59 / 255f, color.R);
            Assert.Equal(196 / 255f, color.G);
            Assert.Equal(96 / 255f, color.B);
            Assert.Equal(1f, color.A);
        }

        [Theory]
        [InlineData(1f, 2f, 3f, 1f)]
        [InlineData(0f, 0f, 0f, 0f)]
        [InlineData(-1f, 1.74f, 1.2f, 100f)]
        public void Color_FloatConstructorRGBA_SetsExpectedComponents(float r, float g, float b, float a)
        {
            Color color = new Color(r, g, b, a);

            Assert.Equal(r, color.R);
            Assert.Equal(g, color.G);
            Assert.Equal(b, color.B);
            Assert.Equal(a, color.A);
        }

        [Theory]
        [InlineData(1f, 2f, 3f)]
        [InlineData(0f, 0f, 0f)]
        [InlineData(-1f, 1.74f, 100f)]
        public void Color_FloatConstructorRGB_SetsExpectedComponents(float r, float g, float b)
        {
            Color color = new Color(r, g, b);

            Assert.Equal(r, color.R);
            Assert.Equal(g, color.G);
            Assert.Equal(b, color.B);
            Assert.Equal(1f, color.A);
        }

        [Theory]
        [InlineData(255, 255, 255, 255)]
        [InlineData(0, 0, 0, 0)]
        public void Color_ByteConstructorRGBA_SetsExpectedComponents(byte r, byte g, byte b, byte a)
        {
            Color color = new Color(r, g, b, a);

            Assert.Equal(r / 255f, color.R);
            Assert.Equal(g / 255f, color.G);
            Assert.Equal(b / 255f, color.B);
            Assert.Equal(a / 255f, color.A);
        }

        [Theory]
        [InlineData(255, 255, 255)]
        [InlineData(0, 0, 0)]
        public void Color_ByteConstructorRGB_SetsExpectedComponents(byte r, byte g, byte b)
        {
            Color color = new Color(r, g, b);

            Assert.Equal(r / 255f, color.R);
            Assert.Equal(g / 255f, color.G);
            Assert.Equal(b / 255f, color.B);
            Assert.Equal(1f, color.A);
        }
    }
}
