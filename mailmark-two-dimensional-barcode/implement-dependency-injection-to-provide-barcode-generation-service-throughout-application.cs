// Title: Dependency Injection Example for Barcode Generation
// Description: Demonstrates how to use a simple DI container to inject a barcode generation service and create a Code128 barcode image.
// Category-Description: Shows a basic implementation of dependency injection for Aspose.BarCode operations. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to generate barcodes, illustrating typical use cases such as creating images in a modular, testable way. Developers looking for DI patterns with Aspose.BarCode can reference this snippet for quick integration.
// Prompt: Implement dependency injection to provide a barcode generation service throughout the application.
// Tags: barcode symbology, generation, code128, png, dependency injection, aspose.barcode, aspose.barcode.generation

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace BarcodeDiExample
{
    /// <summary>
    /// Service contract for generating barcodes.
    /// </summary>
    public interface IBarcodeService
    {
        /// <summary>
        /// Generates a barcode image from the specified text and saves it to the given path.
        /// </summary>
        /// <param name="codeText">The text to encode in the barcode.</param>
        /// <param name="outputPath">The file system path where the image will be saved.</param>
        void Generate(string codeText, string outputPath);
    }

    /// <summary>
    /// Concrete implementation of <see cref="IBarcodeService"/> using Aspose.BarCode.
    /// </summary>
    public class BarcodeService : IBarcodeService
    {
        /// <inheritdoc/>
        public void Generate(string codeText, string outputPath)
        {
            // Create a generator for Code128 symbology with the provided text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Optional: configure basic barcode appearance.
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Barcode.BarHeight.Point = 30f;
                generator.Parameters.Resolution = 300f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        }
    }

    /// <summary>
    /// Minimalistic service collection for registering singleton services.
    /// </summary>
    public class ServiceCollection
    {
        private readonly Dictionary<Type, Type> _registrations = new Dictionary<Type, Type>();

        /// <summary>
        /// Registers a service type with its concrete implementation as a singleton.
        /// </summary>
        /// <typeparam name="TService">The interface or base type of the service.</typeparam>
        /// <typeparam name="TImplementation">The concrete implementation type.</typeparam>
        public void AddSingleton<TService, TImplementation>()
            where TImplementation : TService
        {
            _registrations[typeof(TService)] = typeof(TImplementation);
        }

        /// <summary>
        /// Builds a <see cref="ServiceProvider"/> that can resolve the registered services.
        /// </summary>
        /// <returns>A new <see cref="ServiceProvider"/> instance.</returns>
        public ServiceProvider BuildServiceProvider()
        {
            return new ServiceProvider(_registrations);
        }
    }

    /// <summary>
    /// Simple service provider that resolves singleton services using reflection.
    /// </summary>
    public class ServiceProvider
    {
        private readonly Dictionary<Type, Type> _registrations;
        private readonly Dictionary<Type, object> _singletons = new Dictionary<Type, object>();

        /// <summary>
        /// Initializes a new instance with the given service registrations.
        /// </summary>
        /// <param name="registrations">Mapping of service types to implementation types.</param>
        public ServiceProvider(Dictionary<Type, Type> registrations)
        {
            _registrations = registrations;
        }

        /// <summary>
        /// Resolves a registered service.
        /// </summary>
        /// <typeparam name="T">The service type to resolve.</typeparam>
        /// <returns>An instance of the requested service.</returns>
        public T GetService<T>()
        {
            return (T)GetService(typeof(T));
        }

        private object GetService(Type serviceType)
        {
            // Return existing singleton if already created.
            if (_singletons.TryGetValue(serviceType, out var instance))
                return instance;

            // Ensure the service type has been registered.
            if (!_registrations.TryGetValue(serviceType, out var implementationType))
                throw new ArgumentException($"Service type {serviceType.FullName} not registered.");

            // Require a parameterless constructor for simplicity.
            var ctor = implementationType.GetConstructor(Type.EmptyTypes);
            if (ctor == null)
                throw new ArgumentException($"Implementation type {implementationType.FullName} must have a parameterless constructor.");

            // Instantiate and cache the singleton.
            var createdInstance = ctor.Invoke(null);
            _singletons[serviceType] = createdInstance;
            return createdInstance;
        }
    }

    /// <summary>
    /// Entry point demonstrating DI usage with the barcode generation service.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Configures the DI container, resolves the barcode service, and generates a sample PNG barcode.
        /// </summary>
        static void Main()
        {
            // Setup DI container and register the barcode service.
            var services = new ServiceCollection();
            services.AddSingleton<IBarcodeService, BarcodeService>();
            var provider = services.BuildServiceProvider();

            // Resolve the registered IBarcodeService implementation.
            var barcodeService = provider.GetService<IBarcodeService>();

            // Determine a temporary output directory and ensure it exists.
            string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDiExample");
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "sample.png");

            // Generate the barcode image.
            barcodeService.Generate("1234567890", outputPath);

            // Inform the user where the file was saved.
            Console.WriteLine($"Barcode generated at: {outputPath}");
        }
    }
}