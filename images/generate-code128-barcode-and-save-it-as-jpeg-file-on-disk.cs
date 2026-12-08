// Title: Generate Code128 Barcode and Save as JPEG
// Description: This example creates a Code128 barcode from a numeric string and saves it as a JPEG image file on disk.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, setting visual parameters, and exporting to common image formats. Developers working with barcode creation, customization, and file output can use this pattern for quick integration.
// Prompt: Generate a Code128 barcode and save it as a JPEG file on disk.
// Tags: code128, barcode generation, jpeg output, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the directory where the output image will be saved.
        string outputDirectory = Directory.GetCurrentDirectory();

        // Define the output file name and combine it with the directory path.
        string outputFile = "code128.jpg";
        string outputPath = Path.Combine(outputDirectory, outputFile);

        // Text to encode in the barcode.
        string codeText = "12345678";

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Set the barcode's foreground (bars) color to black.
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;

                // Set the background color of the image to white.
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Save the generated barcode as a JPEG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}