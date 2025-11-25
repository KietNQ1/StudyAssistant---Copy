using System;
using System.Security.Cryptography;

namespace BE.Helpers
{
    /// <summary>
    /// Utility to generate RSA key pairs for JWT signing
    /// </summary>
    public static class RsaKeyGenerator
    {
        /// <summary>
        /// Generate RSA key pair (2048 bits)
        /// </summary>
        public static (string privateKey, string publicKey) GenerateKeyPair()
        {
            using var rsa = RSA.Create(2048);
            
            var privateKey = rsa.ExportRSAPrivateKeyPem();
            var publicKey = rsa.ExportRSAPublicKeyPem();

            return (privateKey, publicKey);
        }

        /// <summary>
        /// Print instructions for generating keys
        /// </summary>
        public static void PrintKeyGenerationInstructions()
        {
            Console.WriteLine("=== RSA Key Generation for JWT ===");
            Console.WriteLine();
            Console.WriteLine("Run this code once to generate your keys:");
            Console.WriteLine();
            Console.WriteLine("var (privateKey, publicKey) = RsaKeyGenerator.GenerateKeyPair();");
            Console.WriteLine("Console.WriteLine(\"Private Key:\");");
            Console.WriteLine("Console.WriteLine(privateKey);");
            Console.WriteLine("Console.WriteLine(\"\\nPublic Key:\");");
            Console.WriteLine("Console.WriteLine(publicKey);");
            Console.WriteLine();
            Console.WriteLine("Then add them to your .env file:");
            Console.WriteLine("JWT_PRIVATE_KEY=<your_private_key>");
            Console.WriteLine("JWT_PUBLIC_KEY=<your_public_key>");
        }
    }

    public static class RsaExtensions
    {
        public static string ExportRSAPrivateKeyPem(this RSA rsa)
        {
            var privateKeyBytes = rsa.ExportRSAPrivateKey();
            return $"-----BEGIN RSA PRIVATE KEY-----\n{Convert.ToBase64String(privateKeyBytes, Base64FormattingOptions.InsertLineBreaks)}\n-----END RSA PRIVATE KEY-----";
        }

        public static string ExportRSAPublicKeyPem(this RSA rsa)
        {
            var publicKeyBytes = rsa.ExportRSAPublicKey();
            return $"-----BEGIN RSA PUBLIC KEY-----\n{Convert.ToBase64String(publicKeyBytes, Base64FormattingOptions.InsertLineBreaks)}\n-----END RSA PUBLIC KEY-----";
        }
    }
}

