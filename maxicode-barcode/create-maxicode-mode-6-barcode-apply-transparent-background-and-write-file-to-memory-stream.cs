// Title: Generate a MaxiCode Mode 6 barcode with transparent background to a memory stream
// Description: Demonstrates creating a MaxiCode Mode 6 barcode, applying a transparent background, and saving it as PNG into a MemoryStream.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure MaxiCode symbology (EncodeTypes.MaxiCode) and visual properties such as background color. It uses BarcodeGenerator, MaxiCodeMode, and BarCodeImageFormat classes, typical for developers needing to produce high‑density 2‑D barcodes for logistics and shipping applications, and to work with in‑memory image data.
// Prompt: Create a MaxiCode Mode 6 barcode, apply a transparent background, and write the file to a memory stream.
// Tags: maxicode, barcode generation, transparent background, memory stream, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a MaxiCode Mode 6 barcode,
/// applies a transparent background, and writes the PNG image to a memory stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and outputs stream information.
    /// </summary>
    static void Main()
    {
        // Text to encode in the MaxiCode barcode
        string codeText = "Sample MaxiCode Mode6";

        // Initialize the barcode generator for MaxiCode symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Configure the MaxiCode to operate in Mode 6 (used for specific data structures)
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode6;

            // Set the background to be fully transparent
            generator.Parameters.BackColor = Color.Transparent;

            // Create a memory stream to hold the generated PNG image
            using (var memoryStream = new MemoryStream())
            {
                // Save the barcode image into the memory stream in PNG format
                generator.Save(memoryStream, BarCodeImageFormat.Png);

                // Output the size of the generated image for verification
                Console.WriteLine($"Barcode generated. Stream length: {memoryStream.Length} bytes.");
            }
        }
    }
}