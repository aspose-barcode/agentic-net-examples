// Title: Encrypt and Decrypt Barcode Generator State XML
// Description: Demonstrates exporting a barcode generator's state to XML, encrypting the XML, then decrypting and importing it to regenerate the barcode image.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showcasing how to use BarcodeGenerator.ExportToXml and BarcodeGenerator.ImportFromXml together with .NET cryptography (Aes) to protect sensitive barcode data. Developers often need to persist barcode settings securely, and this pattern illustrates key API classes (BarcodeGenerator, EncodeTypes, BarCodeImageFormat) and typical use cases such as secure storage, transmission, and later reconstruction of barcodes.
// Prompt: Implement a feature that encrypts the XML state file after ExportToXml to protect sensitive barcode data.
// Tags: barcode symbology, encryption, xml, export, import, aspose.barcode, qr, aes

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR barcode, encrypts its generator state XML,
/// then decrypts the XML to recreate the barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, state export, encryption,
    /// decryption, state import, and image regeneration.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file paths
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string encryptedXmlPath = Path.Combine(outputDir, "generatorState.enc");
        string originalImagePath = Path.Combine(outputDir, "barcode.png");
        string restoredImagePath = Path.Combine(outputDir, "barcodeFromEncrypted.png");

        // Derive a 256‑bit AES key from a password (demo purposes only)
        byte[] key = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("MySecretPassword"));
        // Fixed IV for simplicity; replace with a random IV in production scenarios
        byte[] iv = new byte[16];

        // 1. Generate a QR barcode, export its state to XML, then encrypt the XML
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SensitiveData"))
        {
            // Configure barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Export generator state to an in‑memory XML stream
            using (var xmlStream = new MemoryStream())
            {
                generator.ExportToXml(xmlStream);
                byte[] xmlBytes = xmlStream.ToArray();

                // Encrypt the XML bytes using AES
                using (var aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    using (var encryptor = aes.CreateEncryptor())
                    using (var encryptedStream = new MemoryStream())
                    using (var cryptoStream = new CryptoStream(encryptedStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(xmlBytes, 0, xmlBytes.Length);
                        cryptoStream.FlushFinalBlock();
                        byte[] encryptedData = encryptedStream.ToArray();

                        // Persist the encrypted state to disk
                        File.WriteAllBytes(encryptedXmlPath, encryptedData);
                    }
                }

                // Save the original barcode image for reference
                generator.Save(originalImagePath, BarCodeImageFormat.Png);
            }
        }

        // 2. Decrypt the previously saved XML and import the generator state
        byte[] encryptedContent = File.ReadAllBytes(encryptedXmlPath);
        byte[] decryptedXml;
        using (var aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            using (var decryptor = aes.CreateDecryptor())
            using (var encryptedStream = new MemoryStream(encryptedContent))
            using (var cryptoStream = new CryptoStream(encryptedStream, decryptor, CryptoStreamMode.Read))
            using (var decryptedStream = new MemoryStream())
            {
                cryptoStream.CopyTo(decryptedStream);
                decryptedXml = decryptedStream.ToArray();
            }
        }

        // Import the generator state from the decrypted XML and regenerate the barcode image
        using (var xmlStream = new MemoryStream(decryptedXml))
        {
            var importedGenerator = BarcodeGenerator.ImportFromXml(xmlStream);
            importedGenerator.Save(restoredImagePath, BarCodeImageFormat.Png);
        }

        Console.WriteLine("Barcode state encrypted, saved, decrypted, and regenerated successfully.");
    }
}