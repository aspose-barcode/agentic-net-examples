// Title: Retrieve DotCode version and error correction level from a scanned barcode
// Description: Demonstrates generating a DotCode barcode, scanning it, and attempting to read version and error correction level information using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use the BarcodeGenerator class to create a DotCode symbol and the BarCodeReader class to decode it. Developers working with 2D symbologies often need to extract metadata such as version or error‑correction level; this snippet illustrates the typical workflow and highlights current API limitations.
// Prompt: Obtain DotCode version information and error correction level from a scanned DotCode barcode.
// Tags: dotcode, barcode, version, error-correction, generation, recognition, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a DotCode barcode, reads it back, and attempts to obtain version
/// and error‑correction level information using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder and file path for the generated barcode image
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "DotCodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "dotcode.png");

        // --------------------------------------------------------------
        // Generate a DotCode barcode with the text "Aspose" and save it
        // --------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the X‑dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------
        // Verify that the barcode image was successfully created
        // --------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to generate the barcode image.");
            return;
        }

        // --------------------------------------------------------------
        // Read the barcode from the image and attempt to retrieve version
        // and error correction level information
        // --------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DotCode))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");

                // Aspose.BarCode does not expose DotCode version or error‑correction level
                Console.WriteLine("Version information: not available via Aspose.BarCode API.");
                Console.WriteLine("Error correction level: not available via Aspose.BarCode API.");
                Console.WriteLine();
            }
        }

        // --------------------------------------------------------------
        // Cleanup temporary files (optional)
        // --------------------------------------------------------------
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}