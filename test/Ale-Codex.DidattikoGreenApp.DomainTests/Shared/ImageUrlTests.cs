using System;
using System.Collections.Generic;
using System.Text;
using Ale_Codex.DidattikoGreen.Domain.Shared;
using Ale_Codex.DidattikoGreen.SharedKernel;
using FluentAssertions;

namespace Ale_Codex.DidattikoGreenApp.DomainTests.Shared
{
    public class ImageUrlTests
    {
        [Theory]
        [InlineData("https://example.com/photo.jpg", "https://example.com/photo.jpg")]
        [InlineData("  https://example.com/photo.JPEG  ", "https://example.com/photo.JPEG")]
        [InlineData("folder/cover.png", "folder/cover.png")]
        [InlineData("book.webp", "book.webp")]
        public void Create_WithValidExtension_ShouldTrimAndSucceed(string input, string expected)
        {
            var result = ImageUrl.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be(expected);
            result.Value.ToString().Should().Be(expected);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Create_WhenNullOrWhitespace_ShouldFallbackToDefaultImage(string? input)
        {
            var result = ImageUrl.Create(input);

            result.IsSuccess.Should().BeTrue();
            result.Value.Value.Should().Be("default-book.jpg");
        }

        [Theory]
        [InlineData("https://example.com/document.pdf")]
        [InlineData("https://example.com/image.gif")]
        [InlineData("https://example.com/photo")]
        [InlineData("https://example.com/photo.jpg?size=large")]
        public void Create_WithUnsupportedExtension_ShouldFail(string invalidUrl)
        {
            var result = ImageUrl.Create(invalidUrl);

            result.IsFailure.Should().BeTrue();
            result.Error.Code.Should().Be("ImageUrl.InvalidFormat");
            result.Error.Type.Should().Be(ErrorType.Validation);
        }
    }
}
