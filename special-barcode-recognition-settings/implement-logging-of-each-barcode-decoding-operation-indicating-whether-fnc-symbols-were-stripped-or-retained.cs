// Title: Code128 barcode generation with FNC symbols and StripFNC reading
// Description: Demonstrates creating a Code128 barcode containing FNC1‑FNC3 symbols, then decoding it twice—once preserving and once stripping the FNC characters.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to embed FNC symbols using BarcodeGenerator and control their removal with BarCodeReader.BarcodeSettings.StripFNC. Developers often need to handle FNC characters when integrating with GS1 data streams or custom parsing logic, making this pattern useful for testing and production scenarios.
// Prompt: Implement logging of each barcode decoding operation, indicating whether FNC symbols were stripped or retained.
// Tags: code128, fnc, stripfnc, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation with FNC symbols and decoding with and without stripping them.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode containing FNC symbols, saves it, and reads it twice while logging the StripFNC setting and decoded values.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "FncDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the full path for the barcode image
        string barcodePath = Path.Combine(tempDir, "Code128FNC.png");

        // Build the barcode text: "Aspose" followed by FNC1, FNC2, and FNC3 characters
        string codeText = "Aspose" + (char)0xF1 + (char)0xF2 + (char)0xF3;

        // Generate the Code128 barcode image with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set module size for better readability
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Decode the barcode without stripping FNC symbols (StripFNC = false)
        // -----------------------------------------------------------------
        Console.WriteLine("Read with StripFNC: false");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = false; // Preserve FNC characters in the result
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"StripFNC:false | Type:{result.CodeTypeName} | Text:{result.CodeText}");
            }
        }

        // -----------------------------------------------------------------
        // Decode the barcode with stripping FNC symbols (StripFNC = true)
        // -----------------------------------------------------------------
        Console.WriteLine("Read with StripFNC: true");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true; // Remove FNC characters from the result
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"StripFNC:true  | Type:{result.CodeTypeName} | Text:{result.CodeText}");
            }
        }
    }
}