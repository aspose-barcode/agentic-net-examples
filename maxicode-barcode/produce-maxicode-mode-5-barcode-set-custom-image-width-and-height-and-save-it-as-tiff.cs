// Title: Generate MaxiCode Mode 5 Barcode and Save as TIFF
// Description: Demonstrates how to create a MaxiCode Mode 5 barcode, customize its image dimensions, and export it to a TIFF file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating shipping labels, inventory tags, and other logistics solutions where MaxiCode is required. Developers often need to adjust image size, select specific MaxiCode modes, and output to various image formats.
// Prompt: Produce a MaxiCode Mode 5 barcode, set custom image width and height, and save it as TIFF.
// Tags: maxicode, barcode generation, tiff, aspose.barcode, image size, mode5

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode Mode 5 barcode,
/// customizes its image dimensions, and saves it as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeMode5.tif");
        // Text to encode in the MaxiCode barcode.
        string codeText = "Sample MaxiCode Mode5";

        // Initialize the barcode generator with MaxiCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the generator to automatically size the barcode to the nearest dimensions.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
            // Specify custom image width and height in pixels.
            generator.Parameters.ImageWidth.Pixels = 400f;
            generator.Parameters.ImageHeight.Pixels = 300f;
            // Configure the MaxiCode mode to Mode 5.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode5;
            // Save the generated barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode Mode5 barcode saved to: {outputPath}");
    }
}