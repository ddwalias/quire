using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

/// <summary>Mathcad names claimed for renamed methods in a Quire assembly.</summary>
static class MethodProvenance
{
    /// <summary>(declaring type metadata full name, Quire method name, Mathcad method name, method token), for each claim.</summary>
    public static List<(string Type, string Method, string MathcadMethod, int Token)> Read(MetadataReader md)
    {
        var rows = new List<(string Type, string Method, string MathcadMethod, int Token)>();
        foreach (var handle in md.MethodDefinitions)
        {
            var method = md.GetMethodDefinition(handle);
            foreach (var attributeHandle in method.GetCustomAttributes())
            {
                var attribute = md.GetCustomAttribute(attributeHandle);
                if (FieldProvenance.AttributeType(md, attribute) != "Quire.Mirror.MirrorNameAttribute") continue;
                var blob = md.GetBlobReader(attribute.Value);
                if (blob.ReadUInt16() != 1) continue;
                string? mathcadMethod = blob.ReadSerializedString();
                if (mathcadMethod is null) continue;
                rows.Add((FieldProvenance.FullName(md, method.GetDeclaringType()), md.GetString(method.Name), mathcadMethod,
                    MetadataTokens.GetToken(handle)));
            }
        }
        return rows;
    }
}
