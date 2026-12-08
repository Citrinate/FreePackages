using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SteamKit2;

namespace FreePackages {
	// Write-only converter for SteamKit2.KeyValue.
	// Emitted shape is identical to what System.Text.Json produces by reflecting over
	// KeyValue (Name, Value, Children), so no API response shape changes.
	// Read direction is not used anywhere in this plugin; the type has no public
	// setter for its properties.
	internal sealed class KeyValueConverter : JsonConverter<KeyValue> {
		public override KeyValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
			throw new NotImplementedException();
		}

		public override void Write(Utf8JsonWriter writer, KeyValue value, JsonSerializerOptions options) {
			writer.WriteStartObject();
			writer.WriteString("Name", value.Name);
			writer.WriteString("Value", value.Value);

			if (value.Children == null) {
				writer.WriteNull("Children");
			} else {
				writer.WriteStartArray("Children");

				foreach (KeyValue child in value.Children) {
					Write(writer, child, options);
				}

				writer.WriteEndArray();
			}

			writer.WriteEndObject();
		}
	}
}
