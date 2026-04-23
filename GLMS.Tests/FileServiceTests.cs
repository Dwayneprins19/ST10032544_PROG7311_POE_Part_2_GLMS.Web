using GLMS.Web.Services;
using Microsoft.AspNetCore.Http;
using Moq;

namespace GLMS.Tests
{
    public class FileServiceTests
    {
        private static IFormFile CreateMockFile(string fileName, long sizeBytes = 1024)
        {
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.FileName).Returns(fileName); 
            mockFile.Setup(f => f.Length).Returns(sizeBytes);
            mockFile.Setup(f => f.ContentType).Returns("application/pdf");
            return mockFile.Object;
        }

        [Fact]
        public void ValidateFile_ValidPdf_DoesNotThrow()
        {
            var file = CreateMockFile("signed_contract.pdf", 500 * 1024);

            var exception = Record.Exception(() => FileService.ValidateFile(file)); 
            Assert.Null(exception);
        }

        [Fact]
        public void ValidateFile_ExecutableFile_ThrowsInvalidOperationException()
        {
            var file = CreateMockFile("malware.exe");

            var ex = Assert.Throws<InvalidOperationException>(() =>
                FileService.ValidateFile(file));

            Assert.Contains(".exe", ex.Message);
        }

        [Fact]
        public void ValidateFile_WordDocument_ThrowsInvalidOperationException()
        {
            var file = CreateMockFile("contract_draft.docx");

            Assert.Throws<InvalidOperationException>(() =>
                FileService.ValidateFile(file));
        }

        [Fact]
        public void ValidateFile_JpegImage_ThrowsInvalidOperationException()
        {
            var file = CreateMockFile("scan.jpg");

            var ex = Assert.Throws<InvalidOperationException>(() =>
                FileService.ValidateFile(file));

            Assert.Contains("Only PDF", ex.Message);
        }

        [Fact]
        public void ValidateFile_EmptyFile_ThrowsArgumentException()
        {
            var file = CreateMockFile("empty.pdf", 0);

            Assert.Throws<ArgumentException>(() =>
                FileService.ValidateFile(file));
        }

        [Fact]
        public void ValidateFile_FileOverSizeLimit_ThrowsInvalidOperationException()
        {
            var file = CreateMockFile("huge_contract.pdf", 11 * 1024 * 1024);

            var ex = Assert.Throws<InvalidOperationException>(() =>
                FileService.ValidateFile(file));

            Assert.Contains("size has been exceeded", ex.Message);
        }

        [Fact]
        public void ValidateFile_UppercasePdfExtension_IsAccepted()
        {
            var file = CreateMockFile("Agreement.PDF", 2048);

            var exception = Record.Exception(() => FileService.ValidateFile(file));
            Assert.Null(exception);
        }
    }
}
