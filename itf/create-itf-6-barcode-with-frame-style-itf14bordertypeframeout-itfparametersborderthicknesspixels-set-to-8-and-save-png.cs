// Title: Generate ITF‑6 barcode with external frame and custom border thickness
// Description: Demonstrates creating an ITF‑6 barcode, applying a FrameOut border style with an 8‑pixel thickness, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF6. It shows configuring ITF‑specific parameters such as ITF14BorderType and border thickness, a common requirement for packaging and inventory labeling where a visible frame is needed. Developers working with barcode creation, especially for ITF symbologies, can reference this pattern for customizing appearance before exporting to image formats.
// Prompt: Create ITF‑6 barcode with frame style ITF14BorderType.FrameOut, ITFParameters.BorderThickness.Pixels set to 8, and save PNG.
// Tags: itf6, barcode, frameout, borderthickness, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF‑6 barcode with a FrameOut border and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its frame style and thickness, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "ITF6_FrameOut.png");

        // Initialize the barcode generator for ITF‑6 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Apply the FrameOut border style to the ITF barcode.
            generator.Parameters.Barcode.ITF.BorderType = ITF14BorderType.FrameOut;

            // Set the border thickness to 8 pixels.
            generator.Parameters.Barcode.ITF.BorderThickness.Pixels = 8f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}