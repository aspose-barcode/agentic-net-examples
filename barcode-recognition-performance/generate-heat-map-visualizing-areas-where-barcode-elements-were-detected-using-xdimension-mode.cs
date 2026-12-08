// Title: Heat Map Generation for Detected Barcode Regions Using XDimension Mode
// Description: Demonstrates how to generate a heat‑map image that highlights the areas where barcodes were detected in a combined image, using the XDimension mode of Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode recognition and image processing category. It shows how to compose multiple barcodes on a canvas, recognize them with BarCodeReader, and visualize detection regions using graphics primitives. Developers working with barcode detection, quality analysis, or visual debugging often need to overlay detection results on the source image, and the key API classes involved are BarcodeGenerator, BarCodeReader, BarCodeResult, and Aspose.Drawing graphics objects.
// Prompt: Generate a heat map visualizing areas where barcode elements were detected using XDimension mode.
// Tags: barcode, recognition, heatmap, xdimension, aspose.barcode, image processing, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a composite image of several barcodes,
/// detects them using XDimension mode, and produces a heat‑map overlay
/// indicating the detected regions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, runs recognition, and saves a heat‑map image.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a temporary working folder for intermediate files
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "HeatMapDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Paths for the combined barcode image and the resulting heat‑map
        string combinedPath = Path.Combine(workFolder, "combined.png");
        string heatMapPath = Path.Combine(workFolder, "heatmap.png");

        // --------------------------------------------------------------------
        // Generate sample barcodes and draw them onto a single canvas
        // --------------------------------------------------------------------
        int canvasWidth = 800;
        int canvasHeight = 600;
        using (var canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            using (var gCanvas = Graphics.FromImage(canvas))
            {
                // Fill background with white
                gCanvas.Clear(Aspose.Drawing.Color.White);

                // Define barcode specifications: type, text, and position
                var samples = new (BaseEncodeType type, string text, Point position)[]
                {
                    (EncodeTypes.Code128, "ABC123", new Point(50, 50)),
                    (EncodeTypes.Code128, "DEF456", new Point(300, 120)),
                    (EncodeTypes.Code128, "GHI789", new Point(150, 300)),
                    (EncodeTypes.Code128, "JKL012", new Point(500, 400))
                };

                // Render each barcode onto the canvas
                foreach (var (type, text, pos) in samples)
                {
                    using (var generator = new BarcodeGenerator(type, text))
                    {
                        // Example of a non‑default setting (filled bars disabled)
                        generator.Parameters.Barcode.FilledBars = false;
                        using (var barcodeBmp = generator.GenerateBarCodeImage())
                        {
                            gCanvas.DrawImage(barcodeBmp, pos.X, pos.Y, barcodeBmp.Width, barcodeBmp.Height);
                        }
                    }
                }
            }

            // Save the composed barcode image to disk
            canvas.Save(combinedPath, ImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the combined image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Failed to create the combined barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Recognize barcodes using XDimension mode (minimal X‑dimension)
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(combinedPath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes detected: {results.Length}");
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }

            // ----------------------------------------------------------------
            // Create a heat‑map bitmap and overlay detection regions
            // ----------------------------------------------------------------
            using (var heatMap = new Bitmap(canvasWidth, canvasHeight))
            {
                using (var gHeat = Graphics.FromImage(heatMap))
                {
                    // Start with a white background
                    gHeat.Clear(Aspose.Drawing.Color.White);

                    // Semi‑transparent red brush for the heat‑map overlay
                    using (var brush = new SolidBrush(Aspose.Drawing.Color.FromArgb(128, 255, 0, 0)))
                    {
                        foreach (var result in results)
                        {
                            // Each result provides a rectangle that bounds the detected barcode
                            var rect = result.Region.Rectangle; // RectangleF
                            gHeat.FillRectangle(brush, rect);
                        }
                    }
                }

                // Save the heat‑map image to disk
                heatMap.Save(heatMapPath, ImageFormat.Png);
                Console.WriteLine($"Heat map saved to: {heatMapPath}");
            }
        }

        // --------------------------------------------------------------------
        // Optional cleanup of temporary files (commented out for inspection)
        // --------------------------------------------------------------------
        // Directory.Delete(workFolder, true);
    }
}