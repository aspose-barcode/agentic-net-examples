// Title: Read Code128 PNG barcode, strip FNC symbols, and save cleaned text
// Description: This example reads a PNG image containing a Code128 barcode, removes any Function (FNC) symbols from the decoded text, and writes the cleaned result to a file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs. It shows how to create a barcode image with BarcodeGenerator, decode it with BarCodeReader, configure BarcodeSettings (e.g., StripFNC), and handle the resulting text. Typical for developers needing to process scanned barcodes, clean data, and store results programmatically.
// Prompt: Read a PNG Code128 barcode, strip FNC symbols, and save cleaned text to a file.
// Tags: code128, barcode, read, stripfnc, png, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code128 barcode from a PNG image, stripping FNC symbols,
/// and saving the cleaned text to a file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, strips FNC symbols,
    /// and writes the cleaned text to a temporary file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "code128.png");
        string outputPath = Path.Combine(tempFolder, "cleaned.txt");

        // Generate a Code128 barcode image with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode module size
            generator.Save(barcodePath, BarCodeImageFormat.Png); // Save as PNG
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Read the barcode from the PNG file and strip any FNC symbols from the result
        string cleanedText = string.Empty;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true; // Enable stripping of FNC symbols
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                cleanedText = result.CodeText ?? string.Empty; // Capture the cleaned text
                break; // Process only the first detected barcode
            }
        }

        // Write the cleaned barcode text to the output file
        File.WriteAllText(outputPath, cleanedText);

        // Output the locations of the generated files and the cleaned text
        Console.WriteLine("Barcode image: " + barcodePath);
        Console.WriteLine("Cleaned text saved to: " + outputPath);
        Console.WriteLine("Cleaned text: " + cleanedText);
    }
}