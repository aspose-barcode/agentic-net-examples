// Title: Read PNG Code128 barcode, strip FNC symbols, and save cleaned text
// Description: Demonstrates how to generate a Code128 barcode with FNC symbols, read it from a PNG file, strip the FNC characters, and write the cleaned text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and processing category. It showcases the BarCodeGenerator for creating barcodes, BarCodeReader for decoding, and the StripFNC setting to remove function characters. Typical use cases include cleaning scanned barcode data for downstream processing, such as inventory systems or data entry validation. Developers often need to filter out non-data symbols while limiting decoding to specific symbologies.
// Prompt: Read a PNG Code128 barcode, strip FNC symbols, limit to requested types, and save cleaned filtered text.
// Tags: code128, fnc, strip, barcode, read, png, aspose.barcode, barcodegeneration, barcoderecognition, textcleaning

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading a PNG Code128 barcode, stripping FNC symbols, and saving the cleaned text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode with FNC symbols, reads it, removes the symbols, and writes the result.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for the demo files
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the generated image and the output text file
        string imagePath = Path.Combine(workDir, "code128_fnc.png");
        string outputPath = Path.Combine(workDir, "cleaned_text.txt");

        // Prepare FNC symbols (Unicode placeholders) and compose the barcode text
        string fnc1 = "\u00F1";
        string fnc2 = "\u00F2";
        string fnc3 = "\u00F3";
        string barcodeText = "Sample" + fnc1 + fnc2 + fnc3;

        // Generate a Code128 barcode image that includes the FNC symbols
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, barcodeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set barcode resolution
            generator.Save(imagePath, BarCodeImageFormat.Png);   // Save as PNG
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode from the PNG file, limiting decoding to Code128 and stripping FNC symbols
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true; // Enable removal of FNC characters from the result
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the cleaned text (FNC symbols removed) from the first detected barcode
            string cleanedText = results[0].CodeText ?? string.Empty;

            // Write the cleaned text to the output file
            File.WriteAllText(outputPath, cleanedText);

            // Inform the user about the saved result
            Console.WriteLine($"Cleaned text saved to: {outputPath}");
            Console.WriteLine($"Cleaned Text: {cleanedText}");
        }
    }
}