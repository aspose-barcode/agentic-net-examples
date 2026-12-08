// Title: Generate Code128 barcode PNG using a manually loaded TrueType font
// Description: Demonstrates loading a local TrueType font at runtime and using it to render a Code128 barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode font handling category, showing how to register custom fonts with Aspose.Drawing.Text and apply them via FontMode.Manual. It covers the BarcodeGenerator, EncodeTypes, and FontMode APIs, typical for developers needing precise font control when generating barcodes for packaging, labeling, or inventory systems.
// Prompt: Generate a Code128 PNG from supplied local font, payload, dimensions and style inputs using the documented font-loader helper. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, png, font loading, manual font mode, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Provides methods to register TrueType fonts from a file or a stream with the Aspose.Drawing.Text font collections.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font located at the specified file path.
        /// </summary>
        /// <param name="fontName">Full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream and forward it to the stream‑based registration method.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from an open stream.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            Aspose.Drawing.Text.PrivateFontCollection collection = new Aspose.Drawing.Text.PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed font collection so the barcode generator can use it.
            Aspose.Drawing.Text.InstalledFontCollection installed = new Aspose.Drawing.Text.InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the font data from the stream and adds it to the provided private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to receive the font.</param>
        /// <param name="fontStream">Stream containing the font bytes.</param>
        public static void AddFontData(Aspose.Drawing.Text.PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Load the entire stream into a byte array.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font bytes there.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Register the memory‑resident font with the private collection.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point: loads a local font, configures barcode parameters, and saves a Code128 PNG image.
        /// </summary>
        static void Main()
        {
            // Define sample inputs.
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            string payload = "Aspose.BarCode";
            float xDimensionPixels = 4f;
            float barHeightPixels = 80f;
            string outputPath = "code128.png";

            // Register the custom font so the barcode generator can use it.
            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            // Create and configure the barcode generator.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
            {
                // Set barcode size parameters.
                generator.Parameters.Barcode.XDimension.Pixels = xDimensionPixels;
                generator.Parameters.Barcode.BarHeight.Pixels = barHeightPixels;

                // Apply manual font mode and specify font characteristics.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Arial";
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 10f;

                // Save the generated barcode as a PNG file.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Barcode saved to {outputPath}");
        }
    }
}