using System.Collections;
using Quire.Mpl.Run;

namespace Quire.Engine.Tests;

/// <summary>
/// The parts of Mathcad's <see cref="Factory"/> surface that need no running engine. Engine tests (the Quire
/// interpreter behind the factory) were removed with the interpreter; the factory's NewFactory and engine creation
/// throw until the real engine is mirrored.
/// </summary>
public class EngineApiTests
{
    [Fact]
    public void Factory_AppendPath_appends_to_assembly_path()
    {
        string original = Rts.AssemblyPath;
        try
        {
            Rts.AssemblyPath = "";
            var factory = new Factory();
            factory.AppendPath("dir1");
            Assert.Equal("dir1", Rts.AssemblyPath);
            factory.AppendPath("dir2");
            Assert.Equal("dir1;dir2", Rts.AssemblyPath);
            factory.AppendPath(null!);
            Assert.Equal("dir1;dir2", Rts.AssemblyPath);
        }
        finally
        {
            Rts.AssemblyPath = original;
        }
    }
}
