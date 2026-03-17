using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace BSerializer.Internal;

internal sealed class InternalDeserializer
{
    private readonly List<SerializedTypeDefinition> _definitions = [];

    public T Deserialize<T>(byte[] data) where T : new()
    {
        using var stream = new MemoryStream(data);
        using var reader = new BinaryReader(stream);

        ReadSchema(reader);
        return (T)ReadValue(reader, typeof(T));
    }

    private void ReadSchema(BinaryReader reader)
    {
        var definitionCount = reader.ReadUInt32();
        for (uint i = 0; i < definitionCount; i++)
        {
            var id = reader.ReadUInt32();
            var name = reader.ReadString();
            var propertyCount = reader.ReadUInt32();

            var definition = new SerializedTypeDefinition(id, name);
            for (uint j = 0; j < propertyCount; j++)
            {
                var propId = reader.ReadUInt32();
                var propTypeId = reader.ReadUInt32();
                var propName = reader.ReadString();
                definition.Properties.Add(new SerializedPropertyDefinition(propId, propTypeId, propName));
            }

            _definitions.Add(definition);
        }
    }

    private object ReadValue(BinaryReader reader, Type type)
    {
        if (Primitives.Serializers.TryGetValue(type, out var serializer))
        {
            return serializer.ReadValue(reader);
        }

        var definition = _definitions.First(x => x.Name == type.FullName);
        var obj = Activator.CreateInstance(type)!;
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var propDef in definition.Properties)
        {
            var isNotNull = reader.ReadBoolean();
            if (!isNotNull) continue;

            var property = properties.First(p => p.Name == propDef.Name);
            var value = ReadValue(reader, property.PropertyType);
            property.SetValue(obj, value);
        }

        return obj;
    }
}