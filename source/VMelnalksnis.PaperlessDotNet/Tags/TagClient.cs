// Copyright 2022 Valters Melnalksnis
// Licensed under the Apache License 2.0.
// See LICENSE file in the project root for full license information.

using System;
using System.Net.Http;

using VMelnalksnis.PaperlessDotNet.Serialization;

namespace VMelnalksnis.PaperlessDotNet.Tags;

/// <inheritdoc />
public sealed class TagClient : CrudClientBase<Tag, TagCreation>, ITagClient
{
	/// <summary>Initializes a new instance of the <see cref="TagClient"/> class.</summary>
	/// <param name="httpClient">Http client configured for making requests to the Paperless API.</param>
	/// <param name="serializerOptions">Paperless specific instance of <see cref="System.Text.Json.JsonSerializerOptions"/>.</param>
	public TagClient(HttpClient httpClient, PaperlessJsonSerializerOptions serializerOptions)
		: base(httpClient, serializerOptions)
	{
	}

	/// <inheritdoc />
	protected override Uri ListUri => Routes.Tags.Uri;

	/// <inheritdoc />
	protected override Uri GetPagedUri(int pageSize) => Routes.Tags.PagedUri(pageSize);

	/// <inheritdoc />
	protected override Uri GetIdUri(int id) => Routes.Tags.IdUri(id);
}
