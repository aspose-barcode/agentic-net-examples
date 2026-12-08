// Title: Decode encrypted barcode images in memory
// Description: Demonstrates generating barcodes, encrypting them with a simple XOR cipher, decrypting the images in memory, and decoding the barcodes using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It shows how to work with BarcodeGenerator to create barcodes, apply custom encryption, and then use BarCodeReader with multiple DecodeType values to extract barcode data from decrypted streams. Developers often need to protect barcode images during storage or transmission and later decode them without writing decrypted files to disk.
// Prompt: Decode a set of barcodes from encrypted image files after decrypting them in memory.
// Tags: barcode, encryption, decryption, qr, code128, memorystream, aspnet.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates barcodes, encrypts them, decrypts in memory,
/// and decodes the barcodes using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs generation, encryption, decryption,
    /// and recognition of barcode images.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for encrypted files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcodes to generate (QR and Code128)
        var samples = new List<(BaseEncodeType encodeType, string text)>
        {
            (EncodeTypes.QR, "Hello QR"),
            (EncodeTypes.Code128, "1234567890")
        };

        // Simple XOR encryption key
        byte xorKey = 0xAA;
        var encryptedFiles = new List<string>();

        // Generate barcode images, encrypt them, and save to temporary files
        foreach (var (encodeType, text) in samples)
        {
            using (var generator = new BarcodeGenerator(encodeType, text))
            {
                using (var ms = new MemoryStream())
                {
                    // Save barcode image to memory stream in PNG format
                    generator.Save(ms, BarCodeImageFormat.Png);
                    byte[] plainBytes = ms.ToArray();

                    // Apply XOR encryption to the image bytes
                    byte[] encryptedBytes = new byte[plainBytes.Length];
                    for (int i = 0; i < plainBytes.Length; i++)
                    {
                        encryptedBytes[i] = (byte)(plainBytes[i] ^ xorKey);
                    }

                    // Write encrypted bytes to a file with .enc extension
                    string encryptedPath = Path.Combine(tempFolder, $"{Guid.NewGuid().ToString("N")}.enc");
                    File.WriteAllBytes(encryptedPath, encryptedBytes);
                    encryptedFiles.Add(encryptedPath);
                }
            }
        }

        // Decrypt each encrypted file in memory and decode the barcode
        foreach (string encFile in encryptedFiles)
        {
            if (!File.Exists(encFile))
            {
                Console.WriteLine($"File not found: {encFile}");
                continue;
            }

            // Read encrypted data from file
            byte[] encryptedData = File.ReadAllBytes(encFile);
            // Decrypt using the same XOR key
            byte[] decryptedData = new byte[encryptedData.Length];
            for (int i = 0; i < encryptedData.Length; i++)
            {
                decryptedData[i] = (byte)(encryptedData[i] ^ xorKey);
            }

            using (var ms = new MemoryStream(decryptedData))
            {
                // Initialize BarCodeReader for both QR and Code128 types
                using (var reader = new BarCodeReader(ms, DecodeType.QR, DecodeType.Code128))
                {
                    // Iterate through all detected barcodes
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(encFile)}");
                        Console.WriteLine($"  Barcode type: {result.CodeTypeName}");
                        Console.WriteLine($"  Data: {result.CodeText}");
                    }
                }
            }
        }

        // Attempt to clean up the temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any exceptions during cleanup
        }
    }
}