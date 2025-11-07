using System;

namespace AstroMathLib
{
    /// <summary>
    /// Provides astronomical calculations for Star Velocity, Distance, Temperature, and Event Horizon.
    /// Author: Alexander Thomas | Date: 07/11/2025
    /// </summary>
    public class AstroCalculator
    {
        private const double C = 299792458;                  // Speed of light (m/s)
        private const double G = 6.674e-11;                  // Gravitational constant
        private const double PARSEC = 3.0857e16;             // metres

        /// <summary>
        /// Calculates star velocity using Doppler shift (m/s).
        /// </summary>
        public double StarVelocity(double observed, double rest)
        {
            double delta = observed - rest;
            return (delta / rest) * C;
        }

        /// <summary>
        /// Calculates star distance in parsecs given parallax in arcseconds.
        /// </summary>
        public double StarDistance(double arcseconds)
        {
            if (arcseconds <= 0)
                throw new ArgumentException("Parallax angle must be positive.");
            return 1 / arcseconds;
        }

        /// <summary>
        /// Converts Celsius to Kelvin.
        /// </summary>
        public double ToKelvin(double celsius)
        {
            if (celsius < -273.15)
                throw new ArgumentException("Temperature below absolute zero.");
            return celsius + 273.15;
        }

        /// <summary>
        /// Calculates Schwarzschild radius (event horizon) for a given blackhole mass (kg).
        /// </summary>
        public double EventHorizon(double mass)
        {
            if (mass <= 0)
                throw new ArgumentException("Mass must be positive.");
            return (2 * G * mass) / (C * C);
        }
    }
}