using System.IO;
using BSerializer.Internal.Base;

namespace BSerializer.Internal.Primitive;

internal sealed class DecimalSerializer() : TypeSerializerBase<decimal>((uint)PrimitiveTypeTag.Decimal)
{
    public override decimal ReadValue(BinaryReader reader)
    {
        return reader.ReadDecimal();
    }

    public override void WriteValue(BinaryWriter writer, decimal value)
    {
        writer.Write(value);
    }
}
