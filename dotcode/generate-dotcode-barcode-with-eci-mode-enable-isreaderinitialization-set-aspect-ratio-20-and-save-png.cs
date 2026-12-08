// Title: Generate DotCode barcode with ECI mode and custom aspect ratio
// Description: Demonstrates creating a DotCode barcode in ECI mode, enabling reader initialization, setting an aspect ratio of 2.0, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows typical operations such as configuring ECI encoding, toggling the IsReaderInitialization flag, adjusting visual parameters like aspect ratio, and exporting the barcode to a PNG file—common tasks for developers integrating barcode creation into .NET applications.
// Prompt: Generate a DotCode barcode with ECI mode, enable IsReaderInitialization, set aspect ratio 2.0, and save PNG.
// Tags: dotcode, eci, aspectratio, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with ECI encoding,
/// enables reader initialization, sets a custom aspect ratio, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Create a BarcodeGenerator for DotCode with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Hello"))
        {
            // Configure ECI (Extended Channel Interpretation) mode and UTF-8 encoding.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Enable the hardware reader initialization flag.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Set the visual aspect ratio of the barcode to 2.0.
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}