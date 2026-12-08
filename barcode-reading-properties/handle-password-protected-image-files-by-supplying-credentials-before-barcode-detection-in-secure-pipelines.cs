// Title: Barcode generation, encryption, and detection from password‑protected image
// Description: Demonstrates creating a Code128 barcode, encrypting the image with a password, decrypting it, and detecting barcodes in the resulting image.
// Category-Description: This example belongs to the Aspose.BarCode image security and recognition category. It showcases key API classes such as BarcodeGenerator, BarCodeReader, and .NET cryptography (Aes, Rfc2898DeriveBytes) to protect barcode images and later extract them. Developers often need to store barcodes securely and process them in automated pipelines, requiring password‑based encryption and reliable detection.
// Prompt: Handle password‑protected image files by supplying credentials before barcode detection in secure pipelines.
// Tags: barcode generation, encryption, decryption, password protection, barcode detection, code128, aspose.barcode, aspose.drawing, aes, rfc2898derivebytes

using System;
using System.IO;
using System.Security.Cryptography;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a barcode, encrypting it with a password, decrypting it,
/// and then detecting the barcode using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the full workflow from barcode creation
    /// to encrypted storage and subsequent detection.
    /// </summary>
    static void Main()
    {
        // Sample barcode text to encode.
        string codeText = "1234567890";

        // Generate a PNG image of the barcode and obtain its byte representation.
        byte[] barcodeBytes = GenerateBarcodeImage(codeText);

        // Password used for AES encryption/decryption.
        string password = "SecretPassword";

        // File path where the encrypted barcode image will be stored.
        string encryptedPath = "encrypted.bin";

        // Encrypt the barcode image bytes and write them to the file.
        EncryptToFile(barcodeBytes, password, encryptedPath);

        // Read the encrypted file and decrypt its contents back to image bytes.
        byte[] decryptedBytes = DecryptFromFile(password, encryptedPath);

        // Detect and output barcode information from the decrypted image.
        DetectBarcodes(decryptedBytes);
    }

    /// <summary>
    /// Generates a barcode image in PNG format for the specified text.
    /// </summary>
    /// <param name="text">The data to encode in the barcode.</param>
    /// <returns>Byte array containing the PNG image.</returns>
    static byte[] GenerateBarcodeImage(string text)
    {
        // Create a barcode generator for Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
        {
            // Write the generated image to a memory stream.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                return ms.ToArray();
            }
        }
    }

    /// <summary>
    /// Encrypts the provided data using AES-256 with a password-derived key and writes it to a file.
    /// </summary>
    /// <param name="data">Plain data to encrypt.</param>
    /// <param name="password">Password used for key derivation.</param>
    /// <param name="filePath">Destination file path for the encrypted data.</param>
    static void EncryptToFile(byte[] data, string password, string filePath)
    {
        // Fixed salt for demonstration; in production use a random salt per file.
        byte[] salt = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 };

        // Derive a 256‑bit key and a 128‑bit IV from the password.
        using (var derive = new Rfc2898DeriveBytes(password, salt, 1000))
        {
            byte[] key = derive.GetBytes(32); // AES‑256 key
            byte[] iv = derive.GetBytes(16);  // AES IV

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Create or overwrite the target file.
                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    // Create an encryptor and write encrypted data to the file.
                    using (var encryptor = aes.CreateEncryptor())
                    using (var cryptoStream = new CryptoStream(fs, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(data, 0, data.Length);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Decrypts data from a previously encrypted file using the same password.
    /// </summary>
    /// <param name="password">Password used for key derivation.</param>
    /// <param name="filePath">Path to the encrypted file.</param>
    /// <returns>Decrypted byte array.</returns>
    static byte[] DecryptFromFile(string password, string filePath)
    {
        // Same fixed salt used during encryption.
        byte[] salt = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 };

        // Derive the identical key and IV.
        using (var derive = new Rfc2898DeriveBytes(password, salt, 1000))
        {
            byte[] key = derive.GetBytes(32);
            byte[] iv = derive.GetBytes(16);

            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                // Open the encrypted file for reading.
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    // Create a decryptor and read the plaintext into a memory stream.
                    using (var decryptor = aes.CreateDecryptor())
                    using (var cryptoStream = new CryptoStream(fs, decryptor, CryptoStreamMode.Read))
                    using (var ms = new MemoryStream())
                    {
                        cryptoStream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Detects all supported barcodes in the provided image data and writes results to the console.
    /// </summary>
    /// <param name="imageData">Byte array containing the image to analyze.</param>
    static void DetectBarcodes(byte[] imageData)
    {
        // Load image bytes into a memory stream for the reader.
        using (var ms = new MemoryStream(imageData))
        {
            // Configure the reader to scan for all supported barcode types.
            BaseDecodeType decodeType = DecodeType.AllSupportedTypes;

            using (var reader = new BarCodeReader(ms, decodeType))
            {
                // Iterate through each detected barcode and output its details.
                foreach (var result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"Detected Type: {result.CodeTypeName}");
                    Console.WriteLine($"Decoded Text: {result.CodeText}");
                    Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                }
            }
        }
    }
}