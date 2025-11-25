// =====================================================
// RSA KEY GENERATOR FOR JWT (.NET 8)
// =====================================================
// To use this utility:
// 1. Navigate to: cd StudyAssistant/Untils
// 2. Run: dotnet run
// 3. Copy the output to your .env file
// 4. NEVER commit keys to source control
// =====================================================

using System;
using System.Security.Cryptography;
using System.Text;

namespace KeyGeneratorUtil
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("\nGenerating RSA Key Pair for JWT (2048-bit)...\n");

            try
            {
                var (privateKey, publicKey) = GenerateKeyPair();

                Console.WriteLine("============================================================");
                Console.WriteLine("           RSA KEY PAIR GENERATED SUCCESSFULLY              ");
                Console.WriteLine("============================================================\n");

                Console.WriteLine("Copy these values to your .env file:\n");

                Console.WriteLine($"JWT_PRIVATE_KEY={privateKey}");
                Console.WriteLine();

                Console.WriteLine($"JWT_PUBLIC_KEY={publicKey}");
                Console.WriteLine();

                Console.WriteLine("# Optional: Add these if not already in .env");
                Console.WriteLine("JWT_ISSUER=StudyAssistantAPI");
                Console.WriteLine("JWT_AUDIENCE=StudyAssistantClient");
                Console.WriteLine("JWT_ACCESS_TOKEN_EXPIRATION_MINUTES=15");
                Console.WriteLine("JWT_REFRESH_TOKEN_EXPIRATION_DAYS=7");
                Console.WriteLine();

                Console.WriteLine("============================================================");
                Console.WriteLine("                  SECURITY WARNINGS                         ");
                Console.WriteLine("============================================================");
                Console.WriteLine("✓ Add .env to .gitignore");
                Console.WriteLine("✓ NEVER commit these keys to source control");
                Console.WriteLine("✓ Keep these keys private and secure");
                Console.WriteLine("✓ In production: use Azure Key Vault or AWS Secrets Manager");
                Console.WriteLine("============================================================\n");

                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ ERROR: Failed to generate RSA keys");
                Console.WriteLine($"Details: {ex.Message}\n");
                Environment.Exit(1);
            }
        }

        public static (string privateKey, string publicKey) GenerateKeyPair()
        {
            using var rsa = RSA.Create(2048);

            // Export keys as byte arrays
            byte[] privateKeyBytes = rsa.ExportRSAPrivateKey();
            byte[] publicKeyBytes = rsa.ExportRSAPublicKey();

            // Format as PEM
            string privateKeyPem = FormatAsPem(privateKeyBytes, "RSA PRIVATE KEY");
            string publicKeyPem = FormatAsPem(publicKeyBytes, "RSA PUBLIC KEY");

            return (privateKeyPem, publicKeyPem);
        }

        private static string FormatAsPem(byte[] keyData, string label)
        {
            string base64 = Convert.ToBase64String(keyData);
            var sb = new StringBuilder();

            sb.AppendLine($"-----BEGIN {label}-----");

            // Split into 64-character lines (PEM standard)
            for (int i = 0; i < base64.Length; i += 64)
            {
                int length = Math.Min(64, base64.Length - i);
                sb.AppendLine(base64.Substring(i, length));
            }

            sb.Append($"-----END {label}-----");

            return sb.ToString();
        }
    }
}

