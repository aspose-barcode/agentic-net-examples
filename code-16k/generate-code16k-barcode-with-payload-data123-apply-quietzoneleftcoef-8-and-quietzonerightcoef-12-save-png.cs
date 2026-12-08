// Title: Generate Code16K barcode with custom quiet zones and save as PNG
// Description: Demonstrates creating a Code16K barcode with the payload "DATA123", configuring quiet zone coefficients, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code16K. It shows setting barcode parameters such as XDimension and quiet zone coefficients, then exporting the result to a PNG image. Developers working with barcode creation for inventory, shipping, or labeling often need to customize quiet zones and image formats, making this pattern a common starting point.
// Prompt: Generate a Code16K barcode with payload "DATA123", apply QuietZoneLeftCoef 8 and QuietZoneRightCoef 12, save PNG.
// Tags: code16k, barcode, generation, png, quietzone, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode, customizes quiet zones, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode and handles any errors that may occur.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG file will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code16K.png");

        try
        {
            // Initialize the barcode generator with the desired symbology (Code16K) and data payload.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "DATA123"))
            {
                // Set the module (X) dimension to 2 pixels for better visual clarity.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Configure quiet zone coefficients: left = 8, right = 12.
                generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 8;
                generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 12;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);

                // Inform the user where the file was saved.
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
        }
        // Handle invalid arguments such as unsupported characters or incorrect parameters.
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
        // Catch any other unexpected exceptions.
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}