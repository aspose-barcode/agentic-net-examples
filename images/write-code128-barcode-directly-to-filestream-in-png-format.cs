// Title: Write Code128 barcode directly to a FileStream in PNG format
// Description: Demonstrates how to generate a Code128 barcode and save it as a PNG image using a FileStream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.Code128 and BarCodeImageFormat.Png. Developers often need to create barcodes on the fly and write them to streams for further processing or storage, such as saving to files, databases, or sending over network.
// Prompt: Write a Code128 barcode directly to a FileStream in PNG format.
// Tags: code128, barcode, generation, png, filestream, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode and writes it to a PNG file via a FileStream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, saves it to a temporary PNG file, and outputs the file path.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.png");

        // Ensure the directory for the output file exists; create it if necessary.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Open a FileStream for writing the PNG image.
        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Save the generated barcode directly to the FileStream in PNG format.
                generator.Save(fileStream, BarCodeImageFormat.Png);
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}