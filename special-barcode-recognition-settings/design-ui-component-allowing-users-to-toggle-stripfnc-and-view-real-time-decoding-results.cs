// Title: Code128 Barcode Generation with FNC Characters and StripFNC Decoding
// Description: Generates a Code128 barcode containing FNC1‑FNC3 characters, saves it as PNG, then reads it twice—once with StripFNC disabled and once enabled—to show how the setting affects decoded text.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates using BarcodeGenerator to create barcodes and BarCodeReader to decode them, focusing on handling Function (FNC) characters in Code128. Developers often need to toggle StripFNC to control whether these special characters are retained or removed during decoding, a common requirement in inventory and logistics applications.
// Prompt: Design a UI component allowing users to toggle StripFNC and view real‑time decoding results.
// Tags: barcode, code128, fnc, stripfnc, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with FNC characters and reading it with different StripFNC settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a barcode, saves it, and reads it with StripFNC toggled to illustrate decoding differences.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for the barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(tempFolder))
        {
            Directory.CreateDirectory(tempFolder);
        }

        // Define the full path for the generated barcode image.
        string barcodePath = Path.Combine(tempFolder, "Code128FNC.png");

        // Compose barcode text containing FNC1, FNC2, and FNC3 characters (Unicode U+00F1, U+00F2, U+00F3).
        string codeText = "Aspose" + "\u00F1" + "\u00F2" + "\u00F3";

        // Generate the Code128 barcode and save it as a PNG file.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2; // Set module size.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Simulate a UI toggle for the StripFNC setting: first false, then true.
        bool[] stripFncOptions = new bool[] { false, true };
        for (int i = 0; i < stripFncOptions.Length; i++)
        {
            bool stripFnc = stripFncOptions[i];
            Console.WriteLine($"Read with StripFNC: {stripFnc}");

            // Read the barcode using the current StripFNC option.
            using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                reader.BarcodeSettings.StripFNC = stripFnc;

                // Iterate through all detected barcodes (only one expected here).
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
            }

            Console.WriteLine();
        }
    }
}