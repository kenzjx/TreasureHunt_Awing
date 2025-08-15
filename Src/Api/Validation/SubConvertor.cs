// using System.Text.Json;
// using System.Text.Json.Serialization;
// using Api.Model;
//
// namespace Api.Validation;
//
// public class SubConvertor : JsonConverter<JsonConverter>
// {
//     static JsonSerializerOptions myOptions = new()
//     {
//         NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals | JsonNumberHandling.AllowReadingFromString,
//     };
//     
//     public override JsonConverter? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) 
//     {
//         if (reader.TokenType == JsonTokenType.Null)
//             return null;
//         else if (reader.TokenType != JsonTokenType.StartObject)
//             throw new JsonException();
//         var subClass = new JsonConverter();
//         while (reader.Read())
//         {
//             if (reader.TokenType == JsonTokenType.EndObject)
//                 break;
//             else if (reader.TokenType != JsonTokenType.PropertyName)
//                 throw new JsonException();
//             if (reader.ValueTextEquals("NaaaN"))
//             {
//                 reader.Read();
//                 subClass.Type = JsonSerializer.Deserialize<double>(ref reader, myOptions);
//             }
//             else
//             {
//                 reader.Read();
//                 reader.Skip();
//             }
//         }
//         return subClass;
//     }
//
//     public override void Write(Utf8JsonWriter writer, JsonConverter dateTimeValue, JsonSerializerOptions options)
//     {
//         writer.WriteStartObject();
//         writer.WritePropertyName("NaaaN");
//         JsonSerializer.Serialize(writer, dateTimeValue.Type, myOptions);
//         writer.WriteEndObject();
//     }
// }