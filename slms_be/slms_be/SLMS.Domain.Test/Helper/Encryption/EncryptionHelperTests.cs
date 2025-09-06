using SLMS.Domain.Helper.Encryption;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Tests.Helper.Encryption
{
    [TestFixture]
    public class EncryptionHelperTests
    {
        private const string Key = "1234567890123456"; 
        private const string IV = "6543210987654321"; 

        [Test]
        public void EncryptAndDecrypt_ShouldReturnOriginalText()
        {
            // Arrange
            var original = "Hello, SLMS!";

            // Act
            var encrypted = EncryptionHelper.Encrypt(original, Key, IV);
            var decrypted = EncryptionHelper.Decrypt(encrypted, Key, IV);

            // Assert
            Assert.That(decrypted, Is.EqualTo(original));
        }

        [Test]
        public void Encrypt_InvalidKeyLength_ShouldThrowException()
        {
            Assert.Throws<CryptographicException>(() =>
            {
                EncryptionHelper.Encrypt("test", "short", IV);
            });
        }
    }
}
