// Title: Generate ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode containing Turkish characters using UTF‑8 ECI encoding and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on ECI (Extended Channel Interpretation) support for Unicode text. It shows how to configure DotCode parameters such as columns, aspect ratio, and ECIEncoding using the BarcodeGenerator and its Parameters.Barcode.DotCode API. Developers often need to embed non‑ASCII characters in barcodes for international applications, and this snippet illustrates the typical steps to achieve that with Aspose.BarCode.
// Prompt: Generate an ECI DotCode barcode with text 'İzmir', columns 9, aspect ratio 2.0, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with UTF‑8 ECI encoding and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator with DotCode symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "İzmir"))
        {
            // Configure DotCode-specific settings
            generator.Parameters.Barcode.DotCode.Columns = 9;               // Number of columns
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;       // Aspect ratio (height/width)
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8; // Use UTF‑8 ECI encoding

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}