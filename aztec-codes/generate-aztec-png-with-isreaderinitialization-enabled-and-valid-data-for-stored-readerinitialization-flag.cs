// Title: Generate Aztec Barcode PNG with Reader Initialization Flag
// Description: Demonstrates creating an Aztec barcode image with the IsReaderInitialization flag enabled, saving it as PNG, and then reading the image to verify the flag value.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to configure Aztec-specific properties (such as SymbolMode, LayersCount, and IsReaderInitialization) and BarCodeReader to decode the barcode and access extended Aztec metadata. Developers often need to embed initialization data in Aztec codes for scanner configuration, making this pattern useful for applications that require custom reader behavior.
// Prompt: Generate an Aztec PNG with IsReaderInitialization enabled and valid data for the stored reader-initialization flag.
// Tags: aztec, barcode, generation, recognition, png, isreaderinitialization, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates an Aztec barcode with the reader‑initialization flag set,
/// saves it as a PNG file, and then reads the file to display the flag value.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and reads it back.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory and define the PNG file path.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AztecDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string pngPath = Path.Combine(outputDir, "AztecReaderInit.png");

        // --------------------------------------------------------------------
        // Generate an Aztec barcode with the IsReaderInitialization flag enabled.
        // --------------------------------------------------------------------
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "INIT"))
        {
            // Set basic visual parameters.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure Aztec‑specific options.
            gen.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.FullRange;
            gen.Parameters.Barcode.Aztec.LayersCount = 1; // valid for reader initialization
            gen.Parameters.Barcode.Aztec.IsReaderInitialization = true;

            // Save the barcode as a PNG image.
            gen.Save(pngPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {pngPath}");

        // --------------------------------------------------------------------
        // Read the generated barcode and output the IsReaderInitialization flag.
        // --------------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(pngPath, DecodeType.Aztec))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"IsReaderInitialization: {result.Extended.Aztec.IsReaderInitialization}");
            }
        }
    }
}