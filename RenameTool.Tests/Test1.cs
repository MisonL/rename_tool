using System;
using System.IO;

namespace RenameTool.Tests;

[TestClass]
public sealed class ArgumentsTests
{
    [TestMethod]
    public void Parse_ReturnsName_WhenNameProvided()
    {
        var result = Arguments.Parse(new[] { "--name", "PC-01" });

        Assert.IsNull(result.Error);
        Assert.AreEqual("PC-01", result.RequestedName);
        Assert.IsFalse(result.DebugEnabled);
    }

    [TestMethod]
    public void Parse_ReturnsError_WhenValueMissing()
    {
        var result = Arguments.Parse(new[] { "--name" });

        Assert.IsNotNull(result.Error);
        Assert.IsFalse(result.DebugEnabled);
    }

    [TestMethod]
    public void Parse_SetsDebugFlag_WhenDebugSpecified()
    {
        var result = Arguments.Parse(new[] { "--debug" });

        Assert.IsTrue(result.DebugEnabled);
    }
}

[TestClass]
public sealed class ConfigProviderTests
{
    [TestMethod]
    public void ReadName_SupportsUtf8WithBom()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "\uFEFFcomputer_name=PC-02");

            var name = ConfigProvider.ReadName(path);

            Assert.AreEqual("PC-02", name);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void ReadName_ReturnsNull_WhenFileMissing()
    {
        var name = ConfigProvider.ReadName(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));

        Assert.IsNull(name);
    }
}

[TestClass]
public sealed class NameValidatorTests
{
    [TestMethod]
    public void TryValidate_ReturnsTrue_ForValidName()
    {
        var isValid = NameValidator.TryValidate("SERVER-01", out var error);

        Assert.IsTrue(isValid);
        Assert.IsNull(error);
    }

    [TestMethod]
    public void TryValidate_ReturnsFalse_ForInvalidCharacters()
    {
        var isValid = NameValidator.TryValidate("INVALID!", out var error);

        Assert.IsFalse(isValid);
        Assert.IsNotNull(error);
    }
}
