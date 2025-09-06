using NUnit.Framework;
using SLMS.AI.Helper.Encryption;
using FluentAssertions;
using System.Security.Cryptography;

namespace SLMS.AI.Tests.Helper
{
    [TestFixture]
    public class EncryptionHelperTests
    {
        private const string TestKey = "12345678901234567890123456789012"; // 32 bytes for AES-256
        private const string TestIV = "1234567890123456"; // 16 bytes for AES block size

        #region Encryption Tests

        [Test]
        public void Encrypt_WithValidInput_ShouldReturnEncryptedString()
        {
            // Arrange
            var plainText = "Hello, World!";

            // Act
            var result = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
            result.Should().MatchRegex(@"^[A-Za-z0-9+/]*={0,2}$"); // Base64 format
        }

        [Test]
        public void Encrypt_WithEmptyString_ShouldReturnEncryptedString()
        {
            // Arrange
            var plainText = "";

            // Act
            var result = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
        }

        [Test]
        public void Encrypt_WithSpecialCharacters_ShouldEncryptCorrectly()
        {
            // Arrange
            var plainText = "!@#$%^&*()_+-=[]{}|;':\",./<>?";

            // Act
            var result = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
        }

        [Test]
        public void Encrypt_WithUnicodeCharacters_ShouldEncryptCorrectly()
        {
            // Arrange
            var plainText = "Hello 世界! Привет! こんにちは!";

            // Act
            var result = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
        }

        [Test]
        public void Encrypt_WithLongText_ShouldEncryptCorrectly()
        {
            // Arrange
            var plainText = new string('A', 1000);

            // Act
            var result = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
        }

        [Test]
        public void Encrypt_WithSameInputAndKey_ShouldProduceSameOutput()
        {
            // Arrange
            var plainText = "Test message";

            // Act
            var result1 = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);
            var result2 = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Assert
            result1.Should().Be(result2);
        }

        [Test]
        public void Encrypt_WithDifferentKeys_ShouldProduceDifferentOutputs()
        {
            // Arrange
            var plainText = "Test message";
            var key1 = "12345678901234567890123456789012";
            var key2 = "09876543210987654321098765432109";

            // Act
            var result1 = EncryptionHelper.Encrypt(plainText, key1, TestIV);
            var result2 = EncryptionHelper.Encrypt(plainText, key2, TestIV);

            // Assert
            result1.Should().NotBe(result2);
        }

        [Test]
        public void Encrypt_WithDifferentIVs_ShouldProduceDifferentOutputs()
        {
            // Arrange
            var plainText = "Test message";
            var iv1 = "1234567890123456";
            var iv2 = "6543210987654321";

            // Act
            var result1 = EncryptionHelper.Encrypt(plainText, TestKey, iv1);
            var result2 = EncryptionHelper.Encrypt(plainText, TestKey, iv2);

            // Assert
            result1.Should().NotBe(result2);
        }

        #endregion

        #region Decryption Tests

        [Test]
        public void Decrypt_WithValidEncryptedText_ShouldReturnOriginalText()
        {
            // Arrange
            var plainText = "Hello, World!";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Act
            var result = EncryptionHelper.Decrypt(encryptedText, TestKey, TestIV);

            // Assert
            result.Should().Be(plainText);
        }

        [Test]
        public void Decrypt_WithEmptyString_ShouldReturnEmptyString()
        {
            // Arrange
            var plainText = "";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Act
            var result = EncryptionHelper.Decrypt(encryptedText, TestKey, TestIV);

            // Assert
            result.Should().Be(plainText);
        }

        [Test]
        public void Decrypt_WithSpecialCharacters_ShouldDecryptCorrectly()
        {
            // Arrange
            var plainText = "!@#$%^&*()_+-=[]{}|;':\",./<>?";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Act
            var result = EncryptionHelper.Decrypt(encryptedText, TestKey, TestIV);

            // Assert
            result.Should().Be(plainText);
        }

        [Test]
        public void Decrypt_WithUnicodeCharacters_ShouldDecryptCorrectly()
        {
            // Arrange
            var plainText = "Hello 世界! Привет! こんにちは!";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Act
            var result = EncryptionHelper.Decrypt(encryptedText, TestKey, TestIV);

            // Assert
            result.Should().Be(plainText);
        }

        [Test]
        public void Decrypt_WithLongText_ShouldDecryptCorrectly()
        {
            // Arrange
            var plainText = new string('A', 1000);
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);

            // Act
            var result = EncryptionHelper.Decrypt(encryptedText, TestKey, TestIV);

            // Assert
            result.Should().Be(plainText);
        }

        [Test]
        public void Decrypt_WithWrongKey_ShouldThrowException()
        {
            // Arrange
            var plainText = "Test message";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);
            var wrongKey = "09876543210987654321098765432109";

            // Act & Assert
            var action = () => EncryptionHelper.Decrypt(encryptedText, wrongKey, TestIV);
            action.Should().Throw<CryptographicException>();
        }

        [Test]
        public void Decrypt_WithWrongIV_ShouldThrowException()
        {
            // Arrange
            var plainText = "Test message";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);
            var wrongIV = "6543210654321";

            // Act & Assert
            var action = () => EncryptionHelper.Decrypt(encryptedText, TestKey, wrongIV);
            action.Should().Throw<CryptographicException>();
        }

        [Test]
        public void Decrypt_WithInvalidBase64_ShouldThrowException()
        {
            // Arrange
            var invalidBase64 = "invalid-base64-string!@#";

            // Act & Assert
            var action = () => EncryptionHelper.Decrypt(invalidBase64, TestKey, TestIV);
            action.Should().Throw<FormatException>();
        }

        [Test]
        public void Decrypt_WithCorruptedEncryptedText_ShouldThrowException()
        {
            // Arrange
            var plainText = "Test message";
            var encryptedText = EncryptionHelper.Encrypt(plainText, TestKey, TestIV);
            var corruptedText = encryptedText.Substring(0, encryptedText.Length - 1) + "X";

            // Act & Assert
            var action = () => EncryptionHelper.Decrypt(corruptedText, TestKey, TestIV);
            action.Should().Throw<FormatException>();
        }

        #endregion

        #region Round Trip Tests

        [Test]
        public void EncryptDecrypt_RoundTrip_ShouldPreserveOriginalText()
        {
            // Arrange
            var testCases = new[]
            {
                "Simple text",
                "",
                "!@#$%^&*()",
                "Hello 世界!",
                new string('A', 100),
                "Line 1\nLine 2\r\nLine 3",
                "Tab\tSeparated\tValues"
            };

            foreach (var testCase in testCases)
            {
                // Act
                var encrypted = EncryptionHelper.Encrypt(testCase, TestKey, TestIV);
                var decrypted = EncryptionHelper.Decrypt(encrypted, TestKey, TestIV);

                // Assert
                decrypted.Should().Be(testCase);
            }
        }

        [Test]
        public void EncryptDecrypt_WithDifferentKeySizes_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Test message";
            var keys = new[]
            {
                "1234567890123456", // 16 bytes (AES-128)
                "12345678901234567890123456789012", // 32 bytes (AES-256)
                "1234567890123456789012345678901234567890123456789012345678901234" // 64 bytes (truncated to 32)
            };

            foreach (var key in keys)
            {
                var actualKey = key.Length > 32 ? key.Substring(0, 32) : key.PadRight(32, '0');
                var iv = "1234567890123456";

                // Act
                var encrypted = EncryptionHelper.Encrypt(plainText, actualKey, iv);
                var decrypted = EncryptionHelper.Decrypt(encrypted, actualKey, iv);

                // Assert
                decrypted.Should().Be(plainText);
            }
        }

        #endregion

        #region Edge Cases and Error Handling

        [Test]
        public void Encrypt_WithNullPlainText_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Encrypt(null!, TestKey, TestIV);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Decrypt_WithNullEncryptedText_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Decrypt(null!, TestKey, TestIV);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Encrypt_WithNullKey_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", null!, TestIV);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Encrypt_WithNullIV_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", TestKey, null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Decrypt_WithNullKey_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Decrypt("test", null!, TestIV);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Decrypt_WithNullIV_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Decrypt("test", TestKey, null!);
            action.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Encrypt_WithEmptyKey_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", "", TestIV);
            action.Should().Throw<CryptographicException>();
        }

        [Test]
        public void Encrypt_WithEmptyIV_ShouldThrowException()
        {
            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", TestKey, "");
            action.Should().Throw<CryptographicException>();
        }

        [Test]
        public void Encrypt_WithShortKey_ShouldThrowException()
        {
            // Arrange
            var shortKey = "123"; // Too short for AES

            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", shortKey, TestIV);
            action.Should().Throw<CryptographicException>();
        }

        [Test]
        public void Encrypt_WithShortIV_ShouldThrowException()
        {
            // Arrange
            var shortIV = "123"; // Too short for AES block size

            // Act & Assert
            var action = () => EncryptionHelper.Encrypt("test", TestKey, shortIV);
            action.Should().Throw<CryptographicException>();
        }

        #endregion

        #region Performance Tests

        [Test]
        [Timeout(5000)] // Should complete within 5 seconds
        public void EncryptDecrypt_LargeData_ShouldCompleteQuickly()
        {
            // Arrange
            var largeText = new string('A', 100000); // 100KB of data

            // Act
            var encrypted = EncryptionHelper.Encrypt(largeText, TestKey, TestIV);
            var decrypted = EncryptionHelper.Decrypt(encrypted, TestKey, TestIV);

            // Assert
            decrypted.Should().Be(largeText);
        }

        [Test]
        [Timeout(3000)] // Should complete within 3 seconds
        public void EncryptDecrypt_MultipleOperations_ShouldCompleteQuickly()
        {
            // Arrange
            var testData = "Test data for multiple operations";

            // Act
            for (int i = 0; i < 1000; i++)
            {
                var encrypted = EncryptionHelper.Encrypt(testData, TestKey, TestIV);
                var decrypted = EncryptionHelper.Decrypt(encrypted, TestKey, TestIV);
                decrypted.Should().Be(testData);
            }
        }

        #endregion
    }
} 