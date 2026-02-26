// Copyright 2022 Valters Melnalksnis
// Licensed under the Apache License 2.0.
// See LICENSE file in the project root for full license information.

using System;
using System.Net.Http;

using VMelnalksnis.PaperlessDotNet.Serialization;

namespace VMelnalksnis.PaperlessDotNet.Correspondents;

/// <inheritdoc />
public sealed class CorrespondentClient : CrudClientBase<Correspondent, CorrespondentCreation>, ICorrespondentClient
{
	/// <summary>Initializes a new instance of the <see cref="CorrespondentClient"/> class.</summary>
	/// <param name="httpClient">Http client configured for making requests to the Paperless API.</param>
	/// <param name="serializerOptions">Paperless specific instance of <see cref="System.Text.Json.JsonSerializerOptions"/>.</param>
	public CorrespondentClient(HttpClient httpClient, PaperlessJsonSerializerOptions serializerOptions)
		: base(httpClient, serializerOptions)
	{
	}

	/// <inheritdoc />
	protected override Uri ListUri => Routes.Correspondents.Uri;

	/// <inheritdoc />
	protected override Uri GetPagedUri(int pageSize) => Routes.Correspondents.PagedUri(pageSize);

	/// <inheritdoc />
	protected override Uri GetIdUri(int id) => Routes.Correspondents.IdUri(id);
}
