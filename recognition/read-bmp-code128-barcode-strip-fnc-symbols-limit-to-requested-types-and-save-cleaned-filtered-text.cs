// Title: Read BMP Code128 barcode, strip FNC symbols, and save cleaned text
// Description: Demonstrates generating a Code128 barcode as a BMP image, reading it back, removing any FNC characters, and writing the cleaned result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and BarcodeSettings for post‑processing such as StripFNC. Typical use cases include validating printed barcodes, cleaning scanned data, and integrating barcode data into downstream systems. Developers often need to generate test images, read specific symbologies, and filter unwanted control characters.
// Prompt: Read a BMP Code128 barcode, strip FNC symbols, limit to requested types, and save cleaned filtered text.
// Tags: code128, barcode, read, stripfnc, bmp, text-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code128 barcode, reads it from a BMP file,
/// strips any FNC symbols, and saves the cleaned text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated BMP image and the output text file
        string imagePath = Path.Combine(tempFolder, "code128.bmp");
        string outputPath = Path.Combine(tempFolder, "cleaned.txt");

        // Generate a Code128 barcode and save it as a BMP image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode module size
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode from the BMP, strip FNC symbols, and restrict decoding to Code128
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true; // Enable removal of FNC characters
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Use the first detected result (expected for this demo)
            string cleanedText = results[0].CodeText ?? string.Empty;

            // Write the cleaned barcode text to the output file
            File.WriteAllText(outputPath, cleanedText);

            Console.WriteLine($"Cleaned barcode text saved to: {outputPath}");
            Console.WriteLine($"Text: {cleanedText}");
        }
    }
}