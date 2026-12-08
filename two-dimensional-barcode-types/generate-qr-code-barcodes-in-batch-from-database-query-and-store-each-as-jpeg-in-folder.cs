// Title: Batch QR Code Generation and JPEG Export
// Description: Demonstrates generating multiple QR Code barcodes from a collection of strings and saving each as a JPEG image in a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to create QR Code symbology, configure image parameters such as resolution and colors, and export the result to common image formats like JPEG. Typical use cases include batch creation of product labels, marketing materials, or any scenario where QR codes are generated from database records. Developers often need to loop through data sources, generate barcodes, and store them efficiently for downstream processing or distribution.
/// Prompt: Generate QR Code barcodes in batch from database query and store each as JPEG in folder.
/// Tags: qr code, batch generation, jpeg, aspose.barcode, barcode generation, image export

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates QR Code barcodes in batch and saves each as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Simulates a database query, generates QR codes, and writes them to disk.
    /// </summary>
    static void Main()
    {
        // Simulated database query result: list of QR code texts
        List<string> qrTexts = new List<string>
        {
            "https://example.com/item/1",
            "https://example.com/item/2",
            "https://example.com/item/3"
        };

        // Create a unique output folder inside the system temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Saving QR codes to: {outputFolder}");

        // Iterate over each text value and generate a corresponding QR code image
        for (int i = 0; i < qrTexts.Count; i++)
        {
            string text = qrTexts[i];
            string filePath = Path.Combine(outputFolder, $"QRCode_{i + 1}.jpeg");

            // Initialize the barcode generator with QR symbology and the current text
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, text))
            {
                // Set image resolution to 300 DPI for high‑quality JPEG output
                generator.Parameters.Resolution = 300f;

                // Set the barcode (foreground) color to black
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

                // Save the generated barcode as a JPEG file
                generator.Save(filePath, BarCodeImageFormat.Jpeg);
            }

            Console.WriteLine($"Generated QR code {i + 1}: {filePath}");
        }

        // Note: In a real scenario, the qrTexts list would be populated from a database query.
        // The database access code (e.g., using SqlConnection, SqlCommand) is omitted here
        // because the required database libraries are not available in the snippet runner.
    }
}