// Title: Generate Code128 barcode with embedded FNC symbols and demonstrate StripFNC option
// Description: Creates a Code128 barcode containing FNC1, FNC2, and FNC3 control characters, saves it as PNG, and reads it twice to show the effect of the StripFNC setting.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on the StripFNC property used to control whether Function (FNC) characters are retained or removed during decoding. Developers testing barcode parsing, especially for applications that need to handle or ignore FNC symbols, will find this pattern useful.
// Prompt: Write a script that generates synthetic barcode images containing embedded FNC symbols for testing StripFNC behavior.
// Tags: barcode symbology, generation, recognition, fnc, stripfnc, code128, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with embedded FNC symbols and
/// reading it with different StripFNC settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it, and reads it with StripFNC false and true.
    /// </summary>
    static void Main()
    {
        // Prepare output folder in the system temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "FncBarcodes");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Define FNC characters (FNC1, FNC2, FNC3) using Unicode control codes
        string fnc1 = "\u001D"; // Group Separator (FNC1)
        string fnc2 = "\u001E"; // Record Separator (FNC2)
        string fnc3 = "\u001F"; // Unit Separator (FNC3)

        // Assemble the barcode text with embedded FNC symbols
        string codeText = "Aspose" + fnc1 + fnc2 + fnc3;

        // Generate a Code128 barcode image and save it as PNG
        string barcodePath = Path.Combine(outputFolder, "Code128FNC.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better visibility
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the barcode with StripFNC disabled (FNC characters are retained)
        Console.WriteLine("Read with StripFNC = false:");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // Read the same barcode with StripFNC enabled (FNC characters are removed)
        Console.WriteLine("Read with StripFNC = true:");
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }
    }
}