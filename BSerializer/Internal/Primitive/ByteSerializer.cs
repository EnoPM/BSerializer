using System.IO;
using BSerializer.Internal.Base;

namespace BSerializer.Internal.Primitive;

internal sealed class ByteSerializer() : TypeSerializerBase<byte>((uint)PrimitiveTypeTag.Byte)
{
    public override byte ReadValue(BinaryReader reader)
    {
        return reader.ReadByte();
    }

    public override void WriteValue(BinaryWriter writer, byte value)
    {
        writer.Write(value);
    }
}