using NUnit.Framework;
using System;
using System.Linq;

namespace HordeProtocol.Tests
{
    public class ScriptableObjectValidatorsTests
    {
        [Test]
        public void Validate_ReturnsTrueWhenWaveAssetsAreConfigured()
        {
            bool isValid = WavesValidator.Validate(out var errorsLogs);
            TestContext.Progress.WriteLine($"WavesValidator.Validate returned {isValid}; error entries: {errorsLogs.Count}.");

            foreach (var error in errorsLogs)
            {
                TestContext.Progress.WriteLine($"{error.Item2.name}:{Environment.NewLine}{error.Item1}");
            }

            string errorDetails = string.Join(
                Environment.NewLine,
                errorsLogs.Select(error => $"{error.Item2.name}:{Environment.NewLine}{error.Item1}"));

            Assert.That(isValid, Is.True, "Wave validation errors:" + Environment.NewLine + errorDetails);
        }
    }
}
