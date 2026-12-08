// Title: Replace barcode image source with a new in‑memory bitmap
// Description: This example generates a Code128 barcode, copies it onto a blank bitmap, and then reads the barcode using SetBarCodeImage. It shows how to work with in‑memory images without saving to disk.
// Category-Description: Aspose.BarCode examples for barcode generation and recognition. The sample uses BarcodeGenerator to create a barcode, Aspose.Drawing Bitmap for image manipulation, and BarCodeReader with SetBarCodeImage to decode from a bitmap. Developers often need to process barcodes directly in memory for web services, batch processing, or UI rendering where file I/O is undesirable.
// Prompt: Replace the current bitmap source using SetBarCodeImage to process a different in‑memory image.
// Tags: barcode symbology, generation, recognition, setbarcodeimage, in-memory, code128, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates replacing the barcode image source with a new in‑memory bitmap and decoding it.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, draws it onto a new bitmap, and reads it using SetBarCodeImage.
    /// </summary>
    static void Main()
    {
        // Generate the original barcode image (Code128, value "ABC123")
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            using (Bitmap originalBitmap = generator.GenerateBarCodeImage())
            {
                // Create a new blank bitmap that will serve as the new image source
                using (Bitmap newBitmap = new Bitmap(300, 150, PixelFormat.Format32bppArgb))
                {
                    // Draw the original barcode onto the new bitmap
                    using (Graphics graphics = Graphics.FromImage(newBitmap))
                    {
                        graphics.Clear(Color.White); // Fill background with white
                        graphics.DrawImage(originalBitmap, 0, 0, originalBitmap.Width, originalBitmap.Height);
                    }

                    // Initialize a barcode reader and set the new bitmap as its source
                    using (BarCodeReader reader = new BarCodeReader())
                    {
                        reader.SetBarCodeImage(newBitmap);               // Use the in‑memory bitmap
                        reader.SetBarCodeReadType(DecodeType.Code128);   // Restrict decoding to Code128

                        Console.WriteLine("Decoded results from the new bitmap:");
                        // Iterate through all detected barcodes and output their type and text
                        foreach (BarCodeResult result in reader.ReadBarCodes())
                        {
                            Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                        }
                    }
                }
            }
        }
    }
}