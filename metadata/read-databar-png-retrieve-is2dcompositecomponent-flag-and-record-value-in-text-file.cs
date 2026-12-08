// Title: Read DataBar PNG and Record Is2DCompositeComponent Flag
// Description: Generates a DataBar Expanded barcode PNG, reads it back, extracts the Is2DCompositeComponent flag, and writes the flag value to a text file.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition for DataBar symbologies. It uses BarcodeGenerator to create a DataBar Expanded barcode, then BarCodeReader to decode it and access extended DataBar parameters. Developers working with retail or logistics barcode workflows often need to generate DataBar symbols, verify their properties, and persist metadata such as the Is2DCompositeComponent flag.
// Prompt: Read the DataBar PNG, retrieve Is2DCompositeComponent flag and record the value in a text file.
// Tags: databar, barcode, is2dcompositecomponent, png, text file, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a DataBar Expanded barcode, read its Is2DCompositeComponent flag,
/// and write the flag value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads the flag, and saves the result.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DataBarSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the result text file
        string imagePath = Path.Combine(tempFolder, "databar.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // ------------------------------------------------------------
        // Generate a DataBar Expanded PNG with Is2DCompositeComponent set to true
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Set barcode visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable the 2‑D composite component flag
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = true;

            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode image and retrieve the Is2DCompositeComponent flag
        // ------------------------------------------------------------
        bool is2DComposite = false;
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DatabarExpanded))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Access the extended DataBar parameters from the decoded result
                is2DComposite = result.Extended.DataBar.Is2DCompositeComponent;

                // Assuming only one barcode per image; exit after the first result
                break;
            }
        }

        // ------------------------------------------------------------
        // Write the retrieved flag value to a text file
        // ------------------------------------------------------------
        using (StreamWriter writer = new StreamWriter(resultPath, false))
        {
            writer.WriteLine(is2DComposite);
        }

        // Output the locations of the generated files for verification (optional)
        Console.WriteLine("Image saved to: " + imagePath);
        Console.WriteLine("Result written to: " + resultPath);
    }
}