// Title: Decrypt Encrypted XML State and Restore BarCodeReader
// Description: Demonstrates how to encrypt a BarCodeReader state to XML, decrypt it, and import the state for barcode recognition.
// Category-Description: This example belongs to the Aspose.BarCode state management category, showing how to export a BarCodeReader configuration to XML, secure it with simple encryption, and later restore it using ImportFromXml. It highlights key API classes such as BarCodeReader, BarcodeGenerator, and the ExportToXml/ImportFromXml methods, which developers use for persisting and reusing barcode scanning settings across sessions.
// Prompt: Write code to decrypt an encrypted XML state file before calling ImportFromXml for barcode recognition restoration.
// Tags: qr, encryption, decryption, xml, import, export, barcode, barcodereader, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates encrypting a BarCodeReader state to XML, decrypting it, and restoring the reader for QR code detection.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a QR barcode, exports reader state, encrypts/decrypts the XML, and reads the barcode using the restored state.
    /// </summary>
    static void Main(string[] args)
    {
        // Prepare a temporary working directory
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the barcode image, XML state, and encrypted XML
        string barcodePath = Path.Combine(tempDir, "sample.png");
        string xmlPath = Path.Combine(tempDir, "readerState.xml");
        string encryptedPath = Path.Combine(tempDir, "readerState.enc");

        // 1. Generate a sample QR barcode image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // 2. Create a BarCodeReader, configure it, and export its state to XML
        using (BarCodeReader reader = new BarCodeReader())
        {
            reader.SetBarCodeImage(barcodePath);
            reader.SetBarCodeReadType(DecodeType.QR);
            // Example setting: strip FNC characters from the result
            reader.BarcodeSettings.StripFNC = true;
            reader.ExportToXml(xmlPath);
        }

        // 3. Encrypt the exported XML file using a simple XOR algorithm
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Exported XML file not found.");
            return;
        }

        byte[] xmlBytes = File.ReadAllBytes(xmlPath);
        byte xorKey = 0xAA;
        for (int i = 0; i < xmlBytes.Length; i++)
        {
            xmlBytes[i] ^= xorKey;
        }
        File.WriteAllBytes(encryptedPath, xmlBytes);

        // 4. Decrypt the encrypted XML back into a memory stream
        if (!File.Exists(encryptedPath))
        {
            Console.WriteLine("Encrypted XML file not found.");
            return;
        }

        byte[] encryptedBytes = File.ReadAllBytes(encryptedPath);
        for (int i = 0; i < encryptedBytes.Length; i++)
        {
            encryptedBytes[i] ^= xorKey;
        }

        using (MemoryStream ms = new MemoryStream())
        {
            ms.Write(encryptedBytes, 0, encryptedBytes.Length);
            ms.Position = 0; // Reset stream position for reading

            // 5. Import the BarCodeReader state from the decrypted XML stream
            using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(ms))
            {
                // Image and read type must be set again because they are not stored in the XML
                importedReader.SetBarCodeImage(barcodePath);
                importedReader.SetBarCodeReadType(DecodeType.QR);

                // Read barcodes using the restored reader
                BarCodeResult[] results = importedReader.ReadBarCodes();
                Console.WriteLine($"Barcodes read after import: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }

        // Cleanup temporary files (optional)
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}