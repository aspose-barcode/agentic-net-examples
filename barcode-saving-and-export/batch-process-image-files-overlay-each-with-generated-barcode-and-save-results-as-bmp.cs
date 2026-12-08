// Title: Batch overlay Code128 barcode onto images and save as BMP
// Description: Demonstrates how to generate a Code128 barcode, overlay it onto multiple image files, and save the resulting images in BMP format.
// Category-Description: This example belongs to the Aspose.BarCode image processing category, showcasing the use of BarcodeGenerator (Aspose.BarCode.Generation) together with Aspose.Drawing to batch‑process existing images. Typical scenarios include adding product identifiers, inventory tags, or tracking codes to photos before archiving or printing. Developers often need to generate barcodes, position them on images, and export to a specific format such as BMP for downstream systems.
// Prompt: Batch process image files, overlay each with a generated barcode, and save the results as BMP.
// Tags: barcode symbology, overlay, batch processing, bmp, aspose.barcode, aspose.drawing, code128

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a console application that creates sample images, generates a Code128 barcode for each,
/// overlays the barcode onto the image, and saves the result as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the batch barcode overlay workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a temporary input folder and generate sample PNG images.
        // --------------------------------------------------------------------
        string inputFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatchInput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(inputFolder);
        List<string> inputFiles = new List<string>();

        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(inputFolder, $"Sample{i}.png");
            using (Bitmap bmp = new Bitmap(200, 200))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    // Fill the image with a white background.
                    g.Clear(Aspose.Drawing.Color.White);
                }
                // Save the blank image as PNG.
                bmp.Save(filePath, ImageFormat.Png);
            }
            inputFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // 2. Create a temporary output folder for the processed BMP files.
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatchOutput_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // --------------------------------------------------------------------
        // 3. Process each image: generate a barcode, overlay it, and save as BMP.
        // --------------------------------------------------------------------
        foreach (string inputPath in inputFiles)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"File not found: {inputPath}");
                continue;
            }

            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(outputFolder, fileNameWithoutExt + "_barcode.bmp");

            try
            {
                // Load the original image.
                using (Bitmap original = new Bitmap(inputPath))
                {
                    // Generate a Code128 barcode using the file name as the data.
                    using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, fileNameWithoutExt))
                    {
                        using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
                        {
                            // Draw the barcode onto the original image at the bottom‑right corner.
                            using (Graphics graphics = Graphics.FromImage(original))
                            {
                                int margin = 10;
                                int x = Math.Max(0, original.Width - barcodeBmp.Width - margin);
                                int y = Math.Max(0, original.Height - barcodeBmp.Height - margin);
                                graphics.DrawImage(barcodeBmp, new Rectangle(x, y, barcodeBmp.Width, barcodeBmp.Height));
                            }
                        }
                    }

                    // Save the combined image as BMP.
                    original.Save(outputPath, ImageFormat.Bmp);
                }

                Console.WriteLine($"Processed and saved: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {inputPath}: {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 4. Cleanup (optional): remove temporary folders.
        //    Uncomment the lines below if automatic cleanup is desired.
        // --------------------------------------------------------------------
        // Directory.Delete(inputFolder, true);
        // Directory.Delete(outputFolder, true);
    }
}