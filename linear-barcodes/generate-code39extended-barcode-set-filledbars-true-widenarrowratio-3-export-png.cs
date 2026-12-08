// Title: Generate Code39Extended Barcode with Filled Bars and Custom Ratio
// Description: Creates a Code39Extended barcode, enables filled bars, sets a wide‑narrow ratio of 3, and saves it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use EncodeTypes, BarcodeGenerator, and the Parameters.Barcode settings to produce custom barcodes. Typical use cases include creating machine‑readable labels for inventory, shipping, or asset tracking where specific visual styles (filled bars, ratio adjustments) are required. Developers often need to dynamically select symbologies, configure appearance, and export to common image formats.
// Prompt: Generate a Code39Extended barcode, set FilledBars true, WideNarrowRatio 3, export PNG.
// Tags: code39extended, barcode, generation, filledbars, widenarrowratio, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39Extended barcode with filled bars and a custom wide‑narrow ratio, then saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes it to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the symbology name and the text to encode.
        const string symbologyName = "Code39Extended";
        const string codeText = "123ABC";

        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39Extended.png");

        // Retrieve the EncodeTypes field that matches the requested symbology using reflection.
        var field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            // Symbology not found – inform the user and exit.
            Console.WriteLine($"Symbology not supported: {symbologyName}");
            return;
        }

        // Cast the reflected value to BaseEncodeType for use with BarcodeGenerator.
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        try
        {
            // Create a BarcodeGenerator with the selected encode type and data.
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Enable filled bars for a solid appearance.
                generator.Parameters.Barcode.FilledBars = true;

                // Set the wide‑to‑narrow bar ratio to 3 for visual scaling.
                generator.Parameters.Barcode.WideNarrowRatio = 3;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user of the successful save location.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}