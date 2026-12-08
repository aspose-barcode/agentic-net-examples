// Title: Decode Planet Barcode from Image File
// Description: Demonstrates generating a Planet barcode, saving it to a temporary PNG file, and decoding it to retrieve the original numeric string.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating a Planet symbology barcode and BarCodeReader for decoding it. Typical scenarios include automated barcode creation for inventory systems and subsequent reading for verification or data extraction. Developers often need to work with EncodeTypes, DecodeType, and image formats when handling barcode images in .NET applications.
// Prompt: Decode a Planet barcode image from a file path and retrieve the encoded numeric string.
// Tags: planet, barcode, decode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Planet barcode, saves it as an image, and decodes it.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary barcode image, decodes it, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "PlanetDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "planet.png");

        // Generate a Planet barcode image with the numeric data "123456"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the X-dimension (module width) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as a PNG file
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image file not found: " + imagePath);
            return;
        }

        // Decode the Planet barcode from the saved image and output the encoded text
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Planet))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine("Decoded CodeText: " + result.CodeText);
            }
        }

        // Attempt to clean up temporary files and folder; ignore any errors during cleanup
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup failures are non‑critical; they do not affect program outcome
        }
    }
}