// Title: Generate Aztec barcode and save as PNG
// Description: Demonstrates creating an Aztec barcode with a simple text payload and saving it to a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Aztec to produce 2‑D barcodes. Typical use cases include encoding URLs, identifiers, or any arbitrary data for mobile scanning or document workflows. Developers often need to configure symbology, set content, and export the image in common formats such as PNG, JPEG, or BMP.
// Prompt: Generate an Aztec barcode with payload "AztecExample" and save as AztecDefault.png.
// Tags: aztec, barcode, generation, png, aspose.barcode, example

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputFile = "AztecDefault.png";

        // Initialize the barcode generator with Aztec symbology and the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "AztecExample"))
        {
            // Save the generated barcode image in PNG format.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Aztec barcode saved to {Path.GetFullPath(outputFile)}");
    }
}