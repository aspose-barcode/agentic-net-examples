// Title: Generate Code128 barcode PNG using a custom registered TrueType font
// Description: Demonstrates how to register a TrueType font at runtime and apply it in bold style to a Code128 barcode, saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on custom font handling. It showcases the use of Aspose.BarCode.Generation.BarcodeGenerator, Aspose.Drawing.Text.PrivateFontCollection, and FontMode.Manual to render barcode text with a specific font. Developers often need to embed brand-specific fonts in barcodes for branding or compliance, and this pattern illustrates the typical steps for loading, registering, and applying such fonts in .NET applications.
// Prompt: Generate a Code128 PNG with a supplied registered font and CodeTextParameters.Font.Style set to Bold. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png, custom font, manual font mode, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Provides methods to load and register TrueType fonts from files or streams
    /// so they can be used by Aspose.Drawing for barcode text rendering.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path. The file must be a valid TrueType font.
        /// </summary>
        /// <param name="fontName">Full path to the font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream and forward it to the stream‑based registration method.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from an open stream containing font data.
        /// </summary>
        /// <param name="fontStream">Stream that holds the font bytes.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font data temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed fonts collection so Aspose.Drawing can locate it.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the font bytes from the provided stream and adds them to the private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to populate.</param>
        /// <param name="fontStream">Stream containing the raw font data.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Read the entire stream into a byte array.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font bytes there.
            IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Add the font from memory to the private collection.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs.
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    /// <summary>
    /// Entry point for the barcode generation example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Generates a Code128 barcode using a custom registered font in bold style and saves it as a PNG file.
        /// </summary>
        static void Main()
        {
            // Define the font file name and construct its absolute path.
            string fontFileName = "samplefont.ttf";
            string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fontFileName);

            // Verify that the font file exists before proceeding.
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                return;
            }

            // Register the custom font so it becomes available to Aspose.Drawing.
            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            // Derive the font family name from the file name (without extension).
            string fontFamilyName = Path.GetFileNameWithoutExtension(fontFileName);

            // Initialize the barcode generator for Code128 with sample data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Switch to manual font mode to allow custom font settings.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // Apply the custom font family and set the style to bold.
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = fontFamilyName;
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

                // Optionally specify the font size (points).
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Define the output PNG file path.
                string outputPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "code128.png");

                // Save the generated barcode image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
    }
}