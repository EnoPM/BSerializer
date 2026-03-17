using System.Collections.Generic;
using Xunit;

namespace BSerializer.Tests;

public class SerializerTests
{
    [Fact]
    public void Serialize_Primitives_RoundTrip()
    {
        var original = new PrimitiveModel
        {
            BoolValue = true,
            ByteValue = 42,
            SByteValue = -10,
            ShortValue = -1234,
            UShortValue = 1234,
            IntValue = -100000,
            UIntValue = 100000,
            LongValue = -9999999999L,
            ULongValue = 9999999999UL,
            FloatValue = 3.14f,
            DoubleValue = 2.718281828,
            DecimalValue = 123456.789m,
            CharValue = 'Z',
            StringValue = "Hello BSerializer"
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<PrimitiveModel>(bytes);

        Assert.Equal(original.BoolValue, result.BoolValue);
        Assert.Equal(original.ByteValue, result.ByteValue);
        Assert.Equal(original.SByteValue, result.SByteValue);
        Assert.Equal(original.ShortValue, result.ShortValue);
        Assert.Equal(original.UShortValue, result.UShortValue);
        Assert.Equal(original.IntValue, result.IntValue);
        Assert.Equal(original.UIntValue, result.UIntValue);
        Assert.Equal(original.LongValue, result.LongValue);
        Assert.Equal(original.ULongValue, result.ULongValue);
        Assert.Equal(original.FloatValue, result.FloatValue);
        Assert.Equal(original.DoubleValue, result.DoubleValue);
        Assert.Equal(original.DecimalValue, result.DecimalValue);
        Assert.Equal(original.CharValue, result.CharValue);
        Assert.Equal(original.StringValue, result.StringValue);
    }

    [Fact]
    public void Serialize_ByteArray_RoundTrip()
    {
        var original = new ByteArrayModel
        {
            Data = new byte[] { 1, 2, 3, 255, 0 }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ByteArrayModel>(bytes);

        Assert.Equal(original.Data, result.Data);
    }

    [Fact]
    public void Serialize_NestedObject_RoundTrip()
    {
        var original = new ParentModel
        {
            Name = "Parent",
            Child = new ChildModel
            {
                Value = 42
            }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ParentModel>(bytes);

        Assert.Equal("Parent", result.Name);
        Assert.NotNull(result.Child);
        Assert.Equal(42, result.Child.Value);
    }

    [Fact]
    public void Serialize_NullNestedObject_RoundTrip()
    {
        var original = new ParentModel
        {
            Name = "NoChild",
            Child = null
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ParentModel>(bytes);

        Assert.Equal("NoChild", result.Name);
        Assert.Null(result.Child);
    }

    [Fact]
    public void Serialize_StringArray_RoundTrip()
    {
        var original = new StringArrayModel
        {
            Items = new[] { "A", "B", "C" }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<StringArrayModel>(bytes);

        Assert.Equal(original.Items, result.Items);
    }

    [Fact]
    public void Serialize_IntArray_RoundTrip()
    {
        var original = new IntArrayModel
        {
            Numbers = new[] { 1, 2, 3, 4, 5 }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<IntArrayModel>(bytes);

        Assert.Equal(original.Numbers, result.Numbers);
    }

    [Fact]
    public void Serialize_List_RoundTrip()
    {
        var original = new ListModel
        {
            Names = new List<string> { "Alice", "Bob", "Charlie" }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ListModel>(bytes);

        Assert.Equal(original.Names, result.Names);
    }

    [Fact]
    public void Serialize_Dictionary_RoundTrip()
    {
        var original = new DictionaryModel
        {
            Map = new Dictionary<string, int>
            {
                { "one", 1 },
                { "two", 2 },
                { "three", 3 }
            }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<DictionaryModel>(bytes);

        Assert.Equal(original.Map.Count, result.Map.Count);
        foreach (var kvp in original.Map)
        {
            Assert.Equal(kvp.Value, result.Map[kvp.Key]);
        }
    }

    [Fact]
    public void Serialize_ListOfObjects_RoundTrip()
    {
        var original = new ListOfObjectsModel
        {
            Children = new List<ChildModel>
            {
                new() { Value = 10 },
                new() { Value = 20 },
                new() { Value = 30 }
            }
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ListOfObjectsModel>(bytes);

        Assert.Equal(3, result.Children.Count);
        Assert.Equal(10, result.Children[0].Value);
        Assert.Equal(20, result.Children[1].Value);
        Assert.Equal(30, result.Children[2].Value);
    }

    [Fact]
    public void Serialize_EmptyCollections_RoundTrip()
    {
        var original = new CollectionsModel
        {
            Array = new int[0],
            List = new List<string>(),
            Dict = new Dictionary<string, int>()
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<CollectionsModel>(bytes);

        Assert.Empty(result.Array);
        Assert.Empty(result.List);
        Assert.Empty(result.Dict);
    }

    [Fact]
    public void Serialize_NullString_RoundTrip()
    {
        var original = new ParentModel
        {
            Name = null,
            Child = null
        };

        var bytes = Serializer.Serialize(original);
        var result = Serializer.Deserialize<ParentModel>(bytes);

        Assert.Null(result.Name);
        Assert.Null(result.Child);
    }
}

public class PrimitiveModel
{
    public bool BoolValue { get; set; }
    public byte ByteValue { get; set; }
    public sbyte SByteValue { get; set; }
    public short ShortValue { get; set; }
    public ushort UShortValue { get; set; }
    public int IntValue { get; set; }
    public uint UIntValue { get; set; }
    public long LongValue { get; set; }
    public ulong ULongValue { get; set; }
    public float FloatValue { get; set; }
    public double DoubleValue { get; set; }
    public decimal DecimalValue { get; set; }
    public char CharValue { get; set; }
    public string? StringValue { get; set; }
}

public class ByteArrayModel
{
    public byte[]? Data { get; set; }
}

public class ParentModel
{
    public string? Name { get; set; }
    public ChildModel? Child { get; set; }
}

public class ChildModel
{
    public int Value { get; set; }
}

public class StringArrayModel
{
    public string[]? Items { get; set; }
}

public class IntArrayModel
{
    public int[]? Numbers { get; set; }
}

public class ListModel
{
    public List<string>? Names { get; set; }
}

public class DictionaryModel
{
    public Dictionary<string, int>? Map { get; set; }
}

public class ListOfObjectsModel
{
    public List<ChildModel>? Children { get; set; }
}

public class CollectionsModel
{
    public int[]? Array { get; set; }
    public List<string>? List { get; set; }
    public Dictionary<string, int>? Dict { get; set; }
}
