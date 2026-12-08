// Title: Generate Code128 Barcodes with Visible Human‑Readable Text
// Description: Demonstrates how to create Code128 barcodes and display the main barcode text beneath each image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to produce barcodes with human‑readable text. Typical scenarios include batch creation of product labels, inventory tags, or shipping codes where the encoded data must be visible to users. Developers often need to adjust text location, spacing, and output format when automating barcode image generation.
// Prompt: Show main barcode text for all generated Code128 barcodes by setting CodetextParameters.Visible to true.
// Tags: code128, barcode, human‑readable text, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates multiple Code128 barcodes with the
/// human‑readable text displayed below each barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a set of Code128 barcodes, saves them as PNG
    /// files, and writes the output locations to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Code128Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define a collection of sample Code128 texts to encode
        List<string> codeTexts = new List<string>
        {
            "ABC123",
            "HelloWorld",
            "1234567890",
            "Code128Test",
            "Aspose"
        };

        // Iterate over each text value, generate a barcode, and save it
        foreach (string text in codeTexts)
        {
            // Build the full file path for the PNG image
            string filePath = Path.Combine(outputFolder, $"Code128_{text}.png");

            // Initialize the barcode generator with Code128 symbology and the current text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                // Ensure the human‑readable text is visible below the barcode
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

                // Optional: adjust spacing between barcode and text for better readability
                generator.Parameters.Barcode.CodeTextParameters.Space.Point = 5f;

                // Save the generated barcode image as PNG
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            // Output the location of the generated barcode image
            Console.WriteLine($"Generated barcode for \"{text}\" at: {filePath}");
        }

        // Inform the user that all barcodes have been generated
        Console.WriteLine("All Code128 barcodes generated with visible text.");
    }
}