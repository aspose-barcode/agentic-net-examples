// Title: Convert QR Code Image to DataMatrix Barcode
// Description: Demonstrates how to generate a QR code, read its encoded text, and create an equivalent DataMatrix barcode, preserving the original data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showing how to use BarcodeGenerator and BarCodeReader classes to convert between symbologies. Typical use cases include migrating legacy QR codes to DataMatrix for higher data density or different scanning requirements. Developers often need to extract encoded data from an existing barcode image and re‑encode it in another format using the same API.
// Prompt: Create utility that converts existing QR code images to DataMatrix format while preserving encoded data.
// Tags: barcode, conversion, qrcode, datamatrix, generation, recognition, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that converts a generated QR code image to a DataMatrix barcode
/// while preserving the encoded text. Demonstrates barcode generation, recognition,
/// and re‑encoding using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR code, extracts its data,
    /// and creates a DataMatrix barcode with the same content.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working folder for all generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "QrToDataMatrix_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Sample text that will be encoded into the QR code
        string sampleText = "Aspose.BarCode QR to DataMatrix conversion";

        // ------------------------------------------------------------
        // Step 1: Generate a QR code image and save it to the working folder
        // ------------------------------------------------------------
        string qrPath = Path.Combine(workFolder, "qr.png");
        using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, sampleText))
        {
            // Configure QR specific parameters: use ECI encoding with UTF‑8 and set module size
            qrGenerator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            qrGenerator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            qrGenerator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the QR code as a PNG image
            qrGenerator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // Verify that the QR code image was successfully created
        if (!File.Exists(qrPath))
        {
            Console.WriteLine("Failed to create QR code image.");
            return;
        }

        // ------------------------------------------------------------
        // Step 2: Read the QR code image to extract the encoded text
        // ------------------------------------------------------------
        string extractedText = null;
        using (var reader = new BarCodeReader(qrPath, DecodeType.QR))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                extractedText = result.CodeText;
                break; // Only need the first detected QR code
            }
        }

        // Ensure that text was successfully extracted from the QR code
        if (string.IsNullOrEmpty(extractedText))
        {
            Console.WriteLine("No QR code detected or code text is empty.");
            return;
        }

        // ------------------------------------------------------------
        // Step 3: Generate a DataMatrix barcode using the extracted text
        // ------------------------------------------------------------
        string dmPath = Path.Combine(workFolder, "datamatrix.png");
        using (var dmGenerator = new BarcodeGenerator(EncodeTypes.DataMatrix, extractedText))
        {
            // Set module size for the DataMatrix barcode
            dmGenerator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the DataMatrix barcode as a PNG image
            dmGenerator.Save(dmPath, BarCodeImageFormat.Png);
        }

        // Output the file paths of the generated barcode images
        Console.WriteLine($"QR code image created at: {qrPath}");
        Console.WriteLine($"DataMatrix image created at: {dmPath}");
    }
}