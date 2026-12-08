// Title: Generate and Resize Barcode Image While Preserving DPI
// Description: This example creates a Code128 barcode, saves it as a PNG, then doubles its pixel dimensions while keeping the original DPI unchanged.
// Category-Description: Demonstrates Aspose.BarCode image generation and bitmap manipulation using Aspose.Drawing. It covers generating a barcode with BarcodeGenerator, accessing the resulting Bitmap, and resizing it with Graphics while preserving resolution. Developers working with barcode rendering, image processing, or custom scaling will find this pattern useful for creating high‑resolution outputs.
// Prompt: Generate barcode image, then resize bitmap to double pixel dimensions while preserving original DPI.
// Tags: barcode, code128, image resizing, dpi preservation, aspose.barcode, aspose.drawing, png, bitmap

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, saves the original image,
/// then creates a resized version with double the pixel dimensions while preserving the original DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saves the original bitmap,
    /// resizes it, and saves the resized bitmap.
    /// </summary>
    static void Main()
    {
        // Define output file names for the original and resized images
        string originalPath = "barcode_original.png";
        string resizedPath = "barcode_resized.png";

        // Create a barcode generator for Code128 with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the resolution (DPI) explicitly; default is 96 DPI
            generator.Parameters.Resolution = 96f;

            // Generate the barcode image as a bitmap
            using (Bitmap originalBitmap = generator.GenerateBarCodeImage())
            {
                // Save the original bitmap to a PNG file
                using (FileStream fsOriginal = new FileStream(originalPath, FileMode.Create, FileAccess.Write))
                {
                    originalBitmap.Save(fsOriginal, ImageFormat.Png);
                }

                // Capture original dimensions and DPI values
                int originalWidth = originalBitmap.Width;
                int originalHeight = originalBitmap.Height;
                float dpiX = originalBitmap.HorizontalResolution;
                float dpiY = originalBitmap.VerticalResolution;

                // Compute doubled dimensions for the resized image
                int newWidth = originalWidth * 2;
                int newHeight = originalHeight * 2;

                // Create a new bitmap with the doubled size
                using (Bitmap resizedBitmap = new Bitmap(newWidth, newHeight))
                {
                    // Preserve the original DPI on the new bitmap
                    resizedBitmap.SetResolution(dpiX, dpiY);

                    // Draw the original bitmap scaled onto the new bitmap
                    using (Graphics graphics = Graphics.FromImage(resizedBitmap))
                    {
                        graphics.DrawImage(originalBitmap, 0, 0, newWidth, newHeight);
                    }

                    // Save the resized bitmap to a PNG file
                    using (FileStream fsResized = new FileStream(resizedPath, FileMode.Create, FileAccess.Write))
                    {
                        resizedBitmap.Save(fsResized, ImageFormat.Png);
                    }
                }
            }
        }

        // Output the full paths of the saved images
        Console.WriteLine($"Original barcode saved to: {Path.GetFullPath(originalPath)}");
        Console.WriteLine($"Resized barcode saved to: {Path.GetFullPath(resizedPath)}");
    }
}