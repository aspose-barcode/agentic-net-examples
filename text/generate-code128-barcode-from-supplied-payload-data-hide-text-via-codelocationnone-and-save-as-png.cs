// Title: Generate Code128 barcode without visible text and save as PNG
// Description: Demonstrates creating a Code128 barcode from a string, suppressing the human‑readable text, and writing the image to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as CodeText location using the BarcodeGenerator class. Typical use cases include producing machine‑readable barcodes for packaging or inventory where the text label is not required. Developers often need to adjust CodeTextParameters to hide or position the text, then save the result in common image formats like PNG.
// Prompt: Generate a Code128 barcode from supplied payload data, hide text via CodeLocation.None, and save as PNG.
// Tags: code128, barcode generation, hide text, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode, hides the human‑readable text,
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
public class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    public static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "1234567890";

        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128.png");

        // Create a BarcodeGenerator for Code128 with the specified payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Hide the human‑readable text by setting its location to None.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}