// Title: Generate MaxiCode barcode with embedded logo
// Description: Creates a MaxiCode barcode in mode 5, draws a placeholder company logo at its center, and saves the result as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode generation for MaxiCode symbology, focusing on customizing barcode appearance by embedding an image. It showcases the use of BarcodeGenerator, EncodeTypes, MaxiCodeMode, and drawing APIs (Graphics, Bitmap) to combine barcode data with branding graphics—common tasks for developers building shipping labels, inventory tags, or marketing materials that require both machine-readable data and visual branding.
// Prompt: Generate a MaxiCode barcode with mode five and embed a custom company logo at the center.
// Tags: maxicode, barcode, logo, image, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a MaxiCode barcode (mode 5) and embed a custom logo at its center.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, adds a logo, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "maxicode_mode5.png";

        // Initialize the barcode generator for MaxiCode with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode Text"))
        {
            // Set MaxiCode mode to Mode5 (required for this symbology).
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode5;

            // Configure barcode colors: black bars on a white background.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Generate the barcode image.
            using (var barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Create a placeholder logo bitmap (100x100) with a light gray background.
                using (var logoBmp = new Aspose.Drawing.Bitmap(100, 100))
                {
                    using (var g = Graphics.FromImage(logoBmp))
                    {
                        g.Clear(Aspose.Drawing.Color.LightGray);
                    }

                    // Calculate coordinates to center the logo on the barcode.
                    int x = (barcodeBmp.Width - logoBmp.Width) / 2;
                    int y = (barcodeBmp.Height - logoBmp.Height) / 2;

                    // Draw the logo onto the barcode image.
                    using (var graphics = Graphics.FromImage(barcodeBmp))
                    {
                        graphics.DrawImage(logoBmp, x, y, logoBmp.Width, logoBmp.Height);
                    }

                    // Save the combined image as PNG.
                    barcodeBmp.Save(outputPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                }
            }
        }

        // Output the full path of the saved file for verification.
        Console.WriteLine($"MaxiCode barcode with embedded logo saved to: {Path.GetFullPath(outputPath)}");
    }
}